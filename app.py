import os, secrets, hashlib, hmac, sqlite3, sys, time, re
from pathlib import Path
from fastapi import FastAPI, HTTPException, Header
from fastapi.responses import HTMLResponse
from fastapi.staticfiles import StaticFiles
from pydantic import BaseModel
import requests

BASE_DIR = Path(getattr(sys, "_MEIPASS", Path(__file__).resolve().parent))
STATIC_DIR = BASE_DIR / "static"
DB = os.getenv("DATABASE_PATH", str(Path.cwd() / "nova_games.db"))
ADMIN_TOKEN = os.getenv("ADMIN_TOKEN", "")
WIKIDATA_ENDPOINT = "https://query.wikidata.org/sparql"
TARGET_GAMES = 50000
PAGE_SIZE = 1000
PAGES_PER_SYNC = 5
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
        source TEXT DEFAULT 'Open game data')""")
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
    return {"ok": True}

@app.post("/api/login")
def login(data: Register):
    con = db()
    row = con.execute("SELECT * FROM users WHERE username=?", (data.username,)).fetchone()
    con.close()
    if not row or not hmac.compare_digest(row["password_hash"], password_hash(data.password, row["salt"])):
        raise HTTPException(401, "Неверный логин или пароль")
    return {"ok": True, "username": data.username}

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
