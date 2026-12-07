@echo off
cd /d "%~dp0"
py -3.11 -m venv .venv-build
call .venv-build\Scripts\activate
python -m pip install --upgrade pip
pip install pywebview pyinstaller
pyinstaller --noconfirm --onefile --windowed --name NOVA-GAME-STORE desktop.py
echo EXE: dist\NOVA-GAME-STORE.exe
pause