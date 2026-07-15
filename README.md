# Content Metadata Manager

A take-home assignment implementing a slice of a legal content platform used to manage
publishable "Content Items".

- **Backend:** C# / .NET 8, layered as `CMM.Data` (EF Core persistence) → `CMM.Domain`
  (services, request/response models, AutoMapper) → `ContentMetadataManager.Api`
  (controllers)
- **Tests:** `CMM.Tests` — xUnit unit tests with mocked dependencies
- **Frontend:** Angular 17 (standalone components), TypeScript
- **Bonus:** Python 3 data normalization script

See [`SOLUTION.md`](./SOLUTION.md) for the API shape, design decisions, and trade-offs,
including how AI tools were used while building this.

## Project Structure

```
├── backend/
│   ├── CMM.sln
│   ├── CMM.Data/                          # Persistence layer
│   │   ├── Data/
│   │   ├── Entities/
│   │   └── DataContext.cs                 # EF Core DbContext
│   ├── CMM.Domain/                        # Business logic layer
│   │   ├── Models/
│   │   │   ├── Requests/
│   │   │   └── Responses/
│   │   ├── Services/
│   │   └── Utils/
│   │       └── MappingProfile.cs          # AutoMapper profile
│   ├── CMM.Tests/                         # Unit tests
│   └── ContentMetadataManager.Api/        # ASP.NET Core Web API host
│       ├── Controllers/
│       ├── appsettings.json
│       └── Program.cs
├── frontend/       # Angular 17 SPA
├── python/
│   ├── normalize.py
│   └── sample_input.csv
├── README.md
└── SOLUTION.md
```

## Prerequisites

- .NET SDK 8.x
- Node.js 20 LTS + npm
- Angular CLI 17 (`npm install -g @angular/cli@17`) — optional, `npx ng` also works
- Python 3.8+ (only needed for the bonus script)

## 1. Run the Backend API

```bash
cd backend/ContentMetadataManager.Api
dotnet restore
dotnet run
```

The API starts on `http://localhost:5099`. Swagger UI is available at
`http://localhost:5099/swagger` while running in the Development environment. A handful
of seed items are created automatically on startup (see
`backend/CMM.Data/Data/SeedData.cs`).

### Run the Backend Tests

```bash
cd backend/CMM.Tests
dotnet test
```

The tests in `CMM.Tests` are unit tests: they mock `IContentItemService` / `DataContext`
dependencies rather than starting a real HTTP server, so they run fast and don't depend
on any particular environment.

## 2. Run the Angular Frontend

In a separate terminal:

```bash
cd frontend
npm install
npm start
```

The app is served on `http://localhost:4200` and is pre-configured to call the API at
`http://localhost:5099` (see `src/environments/environment.ts`). Make sure the backend
is already running first.

## 3. Run the Python Normalization Script (Bonus)

```bash
cd python
python3 normalize.py --input sample_input.csv --output normalized_output.json
```

This reads the sample CSV, normalizes each row into the `ContentItem` shape,
de-duplicates by `externalId` (keeping the latest), and writes `normalized_output.json`.
See `SOLUTION.md` for how this file would be imported through the API (not implemented,
per the assignment scope).

## Quick Smoke Test (curl)

```bash
curl "http://localhost:5099/api/content-items"
curl "http://localhost:5099/api/content-items?language=en&status=published"

curl -X POST "http://localhost:5099/api/content-items" \
  -H "Content-Type: application/json" \
  -d '{"externalId":"ext-100","title":"New Article","language":"en","status":"draft","tags":["test"],"body":"Body text"}'
```

## 4. Demo video 

[Content Metadata Manager Demo](https://www.loom.com/share/373c2ad48c8244a591928063ac9092be)
