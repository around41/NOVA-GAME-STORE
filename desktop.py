import os
import sys
import time
import threading
import urllib.request
from pathlib import Path

import uvicorn
import webview


def data_directory():
    root = Path(os.getenv("LOCALAPPDATA", str(Path.home()))) / "NOVA Game Store"
    root.mkdir(parents=True, exist_ok=True)
    return root


def main():
    data_dir = data_directory()
    os.environ["DATABASE_PATH"] = str(data_dir / "nova_games.db")
    config = uvicorn.Config("app:app", host="127.0.0.1", port=8765, log_level="error")
    server = uvicorn.Server(config)
    thread = threading.Thread(target=server.run, daemon=True)
    thread.start()

    url = "http://127.0.0.1:8765"
    ready = False
    for _ in range(100):
        if not thread.is_alive():
            raise RuntimeError("Локальный сервер NOVA GAME STORE завершился с ошибкой.")
        try:
            with urllib.request.urlopen(url + "/health", timeout=1) as response:
                ready = response.status == 200
            if ready:
                break
        except Exception:
            time.sleep(0.25)

    if not ready:
        server.should_exit = True
        raise RuntimeError("Не удалось запустить локальный сервер NOVA GAME STORE.")

    try:
        webview.create_window("NOVA GAME STORE", url, width=1280, height=820,
                              min_size=(900, 600))
        webview.start()
    finally:
        server.should_exit = True
        thread.join(timeout=5)


if __name__ == "__main__":
    main()
