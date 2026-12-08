import os, secrets, hashlib, hmac, sqlite3, sys, time, re
from pathlib import Path
from fastapi import FastAPI, HTTPException, Header
from fastapi.responses import HTMLResponse
from fastapi.staticfiles import StaticFiles
from pydantic import BaseModel
import requests, threading, uuid, urllib.parse

BASE_DIR = Path(getattr(sys, "_MEIPASS", Path(__file__).resolve().parent))
STATIC_DIR = BASE_DIR / "static"
DB = os.getenv("DATABASE_PATH", str(Path.cwd() / "nova_games.db"))
ADMIN_TOKEN = os.getenv("ADMIN_TOKEN", "")
WIKIDATA_ENDPOINT = "https://query.wikidata.org/sparql"
TARGET_GAMES = 50000
PAGE_SIZE = 1000
PAGES_PER_SYNC = 5
DOWNLOAD_DIR = Path(os.getenv('NOVA_DOWNLOAD_DIR', str(Path.home() / 'Downloads' / 'NOVA GAME STORE')))
ALLOWED_DOWNLOAD_HOSTS = {x.strip().lower() for x in os.getenv('NOVA_DOWNLOAD_ALLOWED_HOSTS','').split(',') if x.strip()}
download_jobs = {}
download_lock = threading.Lock()
user_sessions = {}
HEADERS = {
    "User-Agent": "NOVA-GAME-STORE/0.7 (game catalogue; contact: project repository)",
    "Accept": "application/sparql-results+json",
}

app = FastAPI(title="NOVA GAME STORE")
app.mount("/static", StaticFiles(directory=str(STATIC_DIR)), name="static")

def db():
    con = sqlite3.connect(DB)
    con.row_factory = sqlite3.Row
    con.execute("""CREATE TABLE IF NOT EXISTS games (
        appid INTEGER PRIMARY KEY, name TEXT NOT NULL, developer TEXT,
        publisher TEXT, score_rank INTEGER DEFAULT 0, store_url TEXT,
        source TEXT DEFAULT 'Open game data', download_url TEXT, download_filename TEXT)""")
    columns = {r["name"] for r in con.execute("PRAGMA table_info(games)")}
    if "download_url" not in columns: con.execute("ALTER TABLE games ADD COLUMN download_url TEXT")
    if "download_filename" not in columns: con.execute("ALTER TABLE games ADD COLUMN download_filename TEXT")
    con.execute("""CREATE TABLE IF NOT EXISTS users (
        username TEXT PRIMARY KEY, salt TEXT NOT NULL, password_hash TEXT NOT NULL)""")
    con.execute("""CREATE TABLE IF NOT EXISTS favorites (
        username TEXT NOT NULL, appid INTEGER NOT NULL,
        PRIMARY KEY(username, appid))""")
    con.execute("""CREATE TABLE IF NOT EXISTS catalog_state (
        key TEXT PRIMARY KEY, value TEXT NOT NULL)""")
    return con

class Register(BaseModel):
    username: str
    password: str

def password_hash(password, salt):
    return hashlib.pbkdf2_hmac("sha256", password.encode(), salt.encode(), 240000).hex()

@app.on_event("startup")
def startup():
    con = db()
    con.commit()
    con.close()

@app.get("/health")
def health():
    return {"ok": True, "service": "NOVA GAME STORE"}

@app.get("/", response_class=HTMLResponse)
def home():
    return (STATIC_DIR / "index.html").read_text(encoding="utf-8")

@app.get("/api/games")
def games(q: str = "", limit: int = 100, offset: int = 0):
    con = db()
    rows = con.execute(
        "SELECT * FROM games WHERE name LIKE ? ORDER BY name LIMIT ? OFFSET ?",
        (f"%{q}%", min(max(limit,1),250), max(offset,0))
    ).fetchall()
    total = con.execute("SELECT COUNT(*) FROM games").fetchone()[0]
    con.close()
    return {"total": total, "target": TARGET_GAMES, "games": [dict(x) for x in rows]}

@app.post("/api/register")
def register(data: Register):
    if len(data.username) < 3 or len(data.password) < 8:
        raise HTTPException(400, "Username: минимум 3 символа, пароль: минимум 8")
    salt = secrets.token_hex(16)
    con = db()
    try:
        con.execute("INSERT INTO users VALUES (?,?,?)",
                    (data.username, salt, password_hash(data.password, salt)))
        con.commit()
    except sqlite3.IntegrityError:
        raise HTTPException(409, "Имя пользователя занято")
    finally:
        con.close()
    token = secrets.token_urlsafe(32)
    user_sessions[token] = data.username
    return {"ok": True, "username": data.username, "token": token}

@app.post("/api/login")
def login(data: Register):
    con = db()
    row = con.execute("SELECT * FROM users WHERE username=?", (data.username,)).fetchone()
    con.close()
    if not row or not hmac.compare_digest(row["password_hash"], password_hash(data.password, row["salt"])):
        raise HTTPException(401, "Неверный логин или пароль")
    token = secrets.token_urlsafe(32)
    user_sessions[token] = data.username
    return {"ok": True, "username": data.username, "token": token}


def current_user(authorization: str = Header(default="")):
    scheme, _, token = authorization.partition(" ")
    username = user_sessions.get(token) if scheme.lower() == "bearer" else None
    if not username:
        raise HTTPException(401, "Войдите в профиль")
    return username

@app.get("/api/me")
def me(authorization: str = Header(default="")):
    return {"username": current_user(authorization)}

@app.post("/api/logout")
def logout(authorization: str = Header(default="")):
    scheme, _, token = authorization.partition(" ")
    if scheme.lower() == "bearer": user_sessions.pop(token, None)
    return {"ok": True}

@app.get("/api/favorites")
def get_favorites(authorization: str = Header(default="")):
    username = current_user(authorization)
    con = db()
    rows = con.execute("""SELECT g.* FROM favorites f JOIN games g ON g.appid=f.appid
                          WHERE f.username=? ORDER BY g.name""", (username,)).fetchall()
    con.close()
    return {"games": [dict(x) for x in rows]}

@app.post("/api/favorites/{appid}")
def add_favorite(appid: int, authorization: str = Header(default="")):
    username = current_user(authorization)
    con = db()
    exists = con.execute("SELECT 1 FROM games WHERE appid=?", (appid,)).fetchone()
    if not exists:
        con.close()
        raise HTTPException(404, "Игра не найдена в каталоге")
    con.execute("INSERT OR IGNORE INTO favorites(username,appid) VALUES(?,?)", (username, appid))
    con.commit()
    con.close()
    return {"ok": True}

@app.delete("/api/favorites/{appid}")
def remove_favorite(appid: int, authorization: str = Header(default="")):
    username = current_user(authorization)
    con = db()
    con.execute("DELETE FROM favorites WHERE username=? AND appid=?", (username, appid))
    con.commit()
    con.close()
    return {"ok": True}


def validate_download_url(url):
    parsed = urllib.parse.urlparse(url or "")
    host = (parsed.hostname or "").lower()
    if parsed.scheme != "https" or host not in ALLOWED_DOWNLOAD_HOSTS:
        raise HTTPException(400, "Нет проверенной прямой ссылки от разрешённого издателя.")
    return parsed

@app.post("/api/admin/games/{appid}/download")
def set_download(appid: int, payload: dict, x_admin_token: str = Header(default="")):
    if not ADMIN_TOKEN or not hmac.compare_digest(x_admin_token, ADMIN_TOKEN):
        raise HTTPException(403, "Admin token required")
    url = str(payload.get("url", "")).strip()
    validate_download_url(url)
    filename = Path(str(payload.get("filename", "")).strip()).name or f"game-{appid}.installer"
    con = db()
    cur = con.execute("UPDATE games SET download_url=?, download_filename=? WHERE appid=?", (url, filename, appid))
    con.commit()
    con.close()
    if not cur.rowcount: raise HTTPException(404, "Игра не найдена")
    return {"ok": True}

def download_worker(job_id, url, filename):
    job = download_jobs[job_id]
    DOWNLOAD_DIR.mkdir(parents=True, exist_ok=True)
    target = DOWNLOAD_DIR / Path(filename).name
    temp = DOWNLOAD_DIR / (target.name + "." + job_id + ".part")
    try:
        with requests.get(url, headers=HEADERS, stream=True, timeout=(15,60), allow_redirects=False) as response:
            response.raise_for_status()
            total = int(response.headers.get("content-length", "0") or 0)
            done = 0
            with open(temp, "wb") as out:
                for chunk in response.iter_content(1024 * 1024):
                    if job["cancel"]: raise InterruptedError()
                    if chunk:
                        out.write(chunk)
                        done += len(chunk)
                        job["downloaded"] = done
                        job["total"] = total
                        job["progress"] = round(done * 100 / total, 1) if total else 0
        temp.replace(target)
        job.update(status="completed", progress=100, path=str(target))
    except InterruptedError:
        job["status"] = "cancelled"
        temp.unlink(missing_ok=True)
    except Exception as exc:
        job.update(status="error", error=str(exc))
        temp.unlink(missing_ok=True)

@app.post("/api/downloads/{appid}")
def start_download(appid: int):
    con = db()
    game = con.execute("SELECT name,download_url,download_filename FROM games WHERE appid=?", (appid,)).fetchone()
    con.close()
    if not game: raise HTTPException(404, "Игра не найдена")
    if not game["download_url"]: raise HTTPException(409, "Прямая загрузка для этой игры пока не предоставлена издателем.")
    validate_download_url(game["download_url"])
    job_id = uuid.uuid4().hex[:12]
    filename = game["download_filename"] or ("game-" + str(appid) + ".installer")
    with download_lock:
        download_jobs[job_id] = {"id":job_id,"appid":appid,"name":game["name"],"filename":filename,
            "status":"downloading","downloaded":0,"total":0,"progress":0,"cancel":False}
    threading.Thread(target=download_worker,args=(job_id,game["download_url"],filename),daemon=True).start()
    return {"ok":True,"id":job_id}

@app.get("/api/downloads")
def get_downloads():
    with download_lock:
        return {"downloads":[{k:v for k,v in j.items() if k != "cancel"} for j in download_jobs.values()]}

@app.delete("/api/downloads/{job_id}")
def stop_download(job_id: str):
    with download_lock:
        job = download_jobs.get(job_id)
        if not job: raise HTTPException(404, "Загрузка не найдена")
        job["cancel"] = True
    return {"ok":True}

def _sync_catalog():
    con = db()
    imported = 0
    pages = 0
    try:
        row = con.execute("SELECT value FROM catalog_state WHERE key='wikidata_offset'").fetchone()
        offset = int(row["value"]) if row else 0
        for _ in range(PAGES_PER_SYNC):
            sparql = f"""
            SELECT ?item ?itemLabel ?releaseDate WHERE {{
              ?item wdt:P31/wdt:P279* wd:Q7889.
              OPTIONAL {{ ?item wdt:P577 ?releaseDate. }}
              SERVICE wikibase:label {{ bd:serviceParam wikibase:language "en". }}
            }}
            ORDER BY ?item
            LIMIT {PAGE_SIZE}
            OFFSET {offset}
            """
            response = requests.get(
                WIKIDATA_ENDPOINT,
                params={"query": sparql, "format": "json"},
                headers=HEADERS,
                timeout=90,
            )
            response.raise_for_status()
            bindings = response.json().get("results", {}).get("bindings", [])
            if not bindings:
                break
            batch = []
            seen = set()
            for item in bindings:
                uri = item.get("item", {}).get("value", "")
                match = re.search(r"/(Q[0-9]+)$", uri)
                if not match:
                    continue
                qid = match.group(1)
                numeric_id = int(qid[1:])
                name = item.get("itemLabel", {}).get("value", "").strip()
                if not name or name.startswith("Q") and name[1:].isdigit():
                    continue
                if numeric_id in seen:
                    continue
                seen.add(numeric_id)
                batch.append((
                    numeric_id, name, None, None, 0,
                    f"https://www.wikidata.org/wiki/{qid}", "Wikidata"
                ))
            con.executemany(
                """INSERT INTO games(appid,name,developer,publisher,score_rank,store_url,source)
                VALUES(?,?,?,?,?,?,?) ON CONFLICT(appid) DO UPDATE SET
                name=excluded.name, store_url=excluded.store_url, source=excluded.source""",
                batch,
            )
            con.commit()
            imported += len(batch)
            pages += 1
            offset += len(bindings)
            con.execute(
                "INSERT INTO catalog_state(key,value) VALUES('wikidata_offset',?) "
                "ON CONFLICT(key) DO UPDATE SET value=excluded.value",
                (str(offset),)
            )
            con.commit()
            if len(bindings) < PAGE_SIZE:
                break
            time.sleep(0.3)
        total = con.execute("SELECT COUNT(*) FROM games").fetchone()[0]
        return {
            "ok": True, "pages": pages, "processed": imported,
            "unique_games_in_database": total, "target": TARGET_GAMES,
            "target_reached": total >= TARGET_GAMES,
            "next_batch_available": pages > 0,
        }
    finally:
        con.close()

@app.post("/api/sync")
def desktop_sync():
    if os.getenv("NOVA_DESKTOP_MODE") != "1":
        raise HTTPException(404, "Not found")
    try:
        return _sync_catalog()
    except requests.RequestException as exc:
        raise HTTPException(502, f"Не удалось получить открытые данные каталога: {exc}")
    except (ValueError, KeyError) as exc:
        raise HTTPException(502, f"Ошибка обработки данных каталога: {exc}")

@app.post("/api/admin/sync")
def sync_catalog(x_admin_token: str = Header(default="")):
    if not ADMIN_TOKEN or not hmac.compare_digest(x_admin_token, ADMIN_TOKEN):
        raise HTTPException(403, "Admin token required")
    try:
        return _sync_catalog()
    except requests.RequestException as exc:
        raise HTTPException(502, f"Не удалось получить открытые данные каталога: {exc}")
