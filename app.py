import os, secrets, hashlib, hmac, sqlite3, sys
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
app = FastAPI(title="NOVA GAME STORE")
app.mount("/static", StaticFiles(directory=str(STATIC_DIR)), name="static")

def db():
    con = sqlite3.connect(DB)
    con.row_factory = sqlite3.Row
    con.execute("""CREATE TABLE IF NOT EXISTS games (
        appid INTEGER PRIMARY KEY, name TEXT NOT NULL, developer TEXT,
        publisher TEXT, score_rank INTEGER DEFAULT 0, store_url TEXT,
        source TEXT DEFAULT 'SteamSpy')""")
    con.execute("""CREATE TABLE IF NOT EXISTS users (
        username TEXT PRIMARY KEY, salt TEXT NOT NULL, password_hash TEXT NOT NULL)""")
    con.execute("""CREATE TABLE IF NOT EXISTS favorites (
        username TEXT NOT NULL, appid INTEGER NOT NULL,
        PRIMARY KEY(username, appid))""")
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
    rows = con.execute("SELECT * FROM games WHERE name LIKE ? ORDER BY score_rank DESC, name LIMIT ? OFFSET ?",
                       (f"%{q}%", min(max(limit,1),250), max(offset,0))).fetchall()
    total = con.execute("SELECT COUNT(*) FROM games").fetchone()[0]
    con.close()
    return {"total": total, "games": [dict(x) for x in rows]}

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
        for page in range(1, 101):
            response = requests.get(
                "https://steamspy.com/api.php",
                params={"request": "all", "page": page},
                timeout=25,
                headers={"User-Agent": "NOVA-GAME-STORE/0.6"},
            )
            response.raise_for_status()
            payload = response.json()
            if not isinstance(payload, dict) or not payload:
                break
            batch = []
            for key, game in payload.items():
                try:
                    appid = int(game.get("appid", key))
                except (TypeError, ValueError):
                    continue
                name = str(game.get("name") or "").strip()
                if not name or name.lower() == "qa game":
                    continue
                batch.append((
                    appid, name, game.get("developer"), game.get("publisher"),
                    int(game.get("score_rank") or 0),
                    f"https://store.steampowered.com/app/{appid}/", "SteamSpy"
                ))
            con.executemany(
                """INSERT INTO games(appid,name,developer,publisher,score_rank,store_url,source)
                VALUES(?,?,?,?,?,?,?) ON CONFLICT(appid) DO UPDATE SET
                name=excluded.name, developer=excluded.developer, publisher=excluded.publisher,
                score_rank=excluded.score_rank, store_url=excluded.store_url""",
                batch,
            )
            con.commit()
            imported += len(batch)
            pages += 1
            if not batch:
                break
        total = con.execute("SELECT COUNT(*) FROM games").fetchone()[0]
        return {
            "ok": True, "pages": pages, "processed": imported,
            "unique_games_in_database": total, "target": 10000,
            "target_reached": total >= 10000,
        }
    finally:
        con.close()


@app.post("/api/sync")
def desktop_sync():
    # This endpoint is enabled only in the desktop EXE, whose API binds to loopback.
    if os.getenv("NOVA_DESKTOP_MODE") != "1":
        raise HTTPException(404, "Not found")
    try:
        return _sync_catalog()
    except requests.RequestException as exc:
        raise HTTPException(502, f"SteamSpy request failed: {exc}")


@app.post("/api/admin/sync")
def sync_catalog(x_admin_token: str = Header(default="")):
    if not ADMIN_TOKEN or not hmac.compare_digest(x_admin_token, ADMIN_TOKEN):
        raise HTTPException(403, "Admin token required")
    try:
        return _sync_catalog()
    except requests.RequestException as exc:
        raise HTTPException(502, f"SteamSpy request failed: {exc}")
