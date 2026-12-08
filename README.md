# NOVA GAME STORE

Cyber-style game catalogue and Windows desktop application.

## Current scope
- Searchable catalogue of real video game metadata.
- Open game data imported from Wikidata.
- Incremental catalogue import: up to 5,000 records per button press, with a target of 50,000 unique games.
- Search and official information-page links.
- SQLite for local desktop use.
- Windows desktop EXE build through GitHub Actions.

## Data quality
The catalogue count reflects unique records actually saved in the local database. The 50,000 figure is a target, not a pre-filled count. Some records may have incomplete release dates, developers, or publishers. The app does not invent missing information.

The imported metadata is sourced from Wikidata. Game metadata and game files are separate: the catalogue does not provide installers or claim that commercial games are free.

## Run locally (Windows)
1. Install Python 3.11+.
2. Run `run_windows.bat`.
3. Open http://127.0.0.1:8000.

## Import catalogue
In the Windows desktop application, press **ЗАГРУЗИТЬ ИГРЫ**. Each run requests up to five pages of 1,000 records from the public Wikidata Query Service. Press again to continue importing the next batch. Public service availability and query limits may affect import speed.

For hosted administration, set `ADMIN_TOKEN`, then send:
`POST /api/admin/sync` with header `X-Admin-Token: YOUR_TOKEN`.

## Desktop build
The workflow **Build Windows EXE** builds a Windows executable and attaches it to the workflow run. The desktop app uses a local SQLite database on the current PC.
