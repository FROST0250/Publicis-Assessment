# ABC Pharmacy

ABC Pharmacy is a medicine inventory single page application built with React and ASP.NET Core 8 Web API. Data is stored in `backend/Data/medicines.json`.

## Project Structure

```text
Publicis Assessment/
├── client/
└── backend/
```

## Backend

```bash
cd backend
dotnet restore
dotnet run
```

The API runs on the ports configured in `backend/Properties/launchSettings.json`, or on the ASP.NET Core default if no launch profile is used.

Available endpoints:

- `GET /api/medicines`
- `GET /api/medicines?search=Paracetamol`
- `POST /api/medicines`
- `PUT /api/medicines/{id}`
- `DELETE /api/medicines/{id}`

## Frontend

```bash
cd client
npm install
npm run dev
```

By default, the React client calls `http://localhost:5000/api`. If your backend runs on another URL, create `client/.env`:

```text
VITE_API_BASE_URL=http://localhost:5000/api
```

## Notes

- The backend uses dependency injection through `IMedicineService`.
- JSON reads and writes are asynchronous.
- Writes are guarded by a `SemaphoreSlim` and use a temporary file before replacing `medicines.json`.
- The frontend uses React functional components, hooks, Axios, debounced search, add, edit, and delete flows.
