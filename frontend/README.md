# Frontend (React + Vite + Material UI)

Requirements: Node.js + npm

To run:

```bash
cd frontend
npm install
npm run dev
```

Set `VITE_API_URL` if your API is at a different address (default: `http://localhost:5000/api`).

Node version

This project targets Node.js LTS `24.14.1`. When running locally prefer `v24.14.1` or newer.

## Docker (development)

You can run the frontend inside Docker (useful if Node.js is not installed locally).

From the repo root, build and run with docker-compose:

```bash
docker-compose up --build
```

This maps the container port `5173` to the host. By default the frontend will try to reach the API at `http://host.docker.internal:5000/api`; set `VITE_API_URL` to override:

```bash
VITE_API_URL="http://host.docker.internal:5000/api" docker-compose up --build
```

Notes:
- Files are mounted into the container for live edit during development.
- If `host.docker.internal` is unavailable on your platform, set `VITE_API_URL` to the API host reachable from the container.
