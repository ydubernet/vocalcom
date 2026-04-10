# Orders Management

This workspace contains two projects:

- `OrdersManager` — .NET in-memory Orders API
- `frontend` — React + Vite UI (Material UI)

Quick start

Backend (OrdersManager):

```powershell
cd OrdersManager
dotnet restore
dotnet build
dotnet run
```

Run tests:

```powershell
cd OrdersManager
dotnet test
```

Frontend:

```bash
cd frontend
npm install
npm run dev
```

The frontend expects the API at `http://localhost:5000/api` by default. Set `VITE_API_URL` to override.
