# NOVA GAME STORE

Cyber-style game catalogue and desktop launcher starter.

## Current scope
- Real game metadata import from SteamSpy (metadata only; it does not provide game installers).
- Search and platform filters.
- Official store links for games that are not legally redistributable.
- SQLite for local development; PostgreSQL via DATABASE_URL for hosted deployment.
- Windows desktop EXE build through GitHub Actions.

## Important
NOVA GAME STORE does not crack games, bypass DRM, or redistribute paid games without permission. The catalogue links to official stores. Direct downloads can be added only for games/files whose licences permit redistribution.

The 10,000-game target is not pre-filled with fake entries. The catalogue count reflects successfully imported unique records.

## Run locally (Windows)
1. Install Python 3.11+.
2. Run `run_windows.bat`.
3. Open http://127.0.0.1:8000.

## Import catalogue
Set `ADMIN_TOKEN`, then send:
`POST /api/admin/sync` with header `X-Admin-Token: YOUR_TOKEN`.
The importer requests public SteamSpy metadata. Availability/rate limits may prevent reaching 10,000 in one run.

## Deploy
See `render.yaml`. Configure `DATABASE_URL` with a PostgreSQL connection string and set a strong `ADMIN_TOKEN`.

## Desktop build
The workflow **Build Windows EXE** builds a Windows executable and attaches it to the workflow run. The EXE is a desktop webview wrapper around the app; the server must be hosted separately for shared online accounts/catalogue.
