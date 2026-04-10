# OrdersManager (Backend)

Simple in-memory Orders API.

Requirements: .NET 10 SDK

Run:

```powershell
cd OrdersManager
dotnet restore
dotnet run
```

Endpoints:
- `GET /api/orders`
- `POST /api/orders` (body: JSON Order without `Id`)
- `PUT /api/orders/{id}` (body: `{ "status": "Completed" }`)
- `DELETE /api/orders/{id}`

CORS is enabled to allow a local frontend.
