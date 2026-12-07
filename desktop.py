import os, webview
URL = os.getenv("NOVA_SERVER_URL", "http://127.0.0.1:8000")
webview.create_window("NOVA GAME STORE", URL, width=1280, height=820, min_size=(900,600))
webview.start()