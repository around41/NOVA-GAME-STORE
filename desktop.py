import os
import sys
import time
import threading
import urllib.request
import logging
import traceback
from pathlib import Path

# Resolve a writable user-data directory before importing app.py, because app.py
# reads DATABASE_PATH at import time.
def data_directory():
    base = Path(os.getenv("LOCALAPPDATA") or Path.home())
    root = base / "NOVA Game Store"
    root.mkdir(parents=True, exist_ok=True)
    return root


DATA_DIR = data_directory()
LOG_FILE = DATA_DIR / "startup.log"
os.environ["DATABASE_PATH"] = str(DATA_DIR / "nova_games.db")
os.environ["NOVA_DESKTOP_MODE"] = "1"

logging.basicConfig(
    filename=str(LOG_FILE),
    level=logging.INFO,
    format="%(asctime)s %(levelname)s %(name)s: %(message)s",
    encoding="utf-8",
    force=True,
)
logger = logging.getLogger("nova-desktop")

try:
    import uvicorn
    import webview
    from app import app
except BaseException:
    LOG_FILE.write_text(traceback.format_exc(), encoding="utf-8")
    raise


def main():
    logger.info("Starting NOVA GAME STORE")
    logger.info("Database: %s", os.environ["DATABASE_PATH"])

    try:
        config = uvicorn.Config(
            app,
            host="127.0.0.1",
            port=8765,
            log_level="info",
            access_log=True,
        )
        server = uvicorn.Server(config)
        server_errors = []

        def run_server():
            try:
                server.run()
                logger.info("Uvicorn server thread stopped; should_exit=%s", server.should_exit)
            except BaseException:
                details = traceback.format_exc()
                server_errors.append(details)
                logger.exception("Uvicorn server crashed")

        thread = threading.Thread(target=run_server, daemon=True, name="nova-api")
        thread.start()

        url = "http://127.0.0.1:8765"
        ready = False
        for _ in range(160):
            if not thread.is_alive():
                details = server_errors[-1] if server_errors else "Uvicorn остановился без исключения. См. startup.log."
                raise RuntimeError(details)
            try:
                with urllib.request.urlopen(url + "/health", timeout=1) as response:
                    ready = response.status == 200
                if ready:
                    break
            except Exception:
                time.sleep(0.25)

        if not ready:
            server.should_exit = True
            raise RuntimeError("Сервер не ответил на /health за 40 секунд. См. startup.log.")

        logger.info("Server ready; opening desktop window")
        try:
            webview.create_window(
                "NOVA GAME STORE",
                url,
                width=1280,
                height=820,
                min_size=(900, 600),
            )
            webview.start()
        finally:
            server.should_exit = True
            thread.join(timeout=5)
    except BaseException:
        logger.exception("Application startup failed")
        raise


if __name__ == "__main__":
    main()
