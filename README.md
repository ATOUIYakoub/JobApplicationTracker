# Job Application Tracker

A REST API for tracking job applications through the hiring pipeline — company, role, status, notes, and a full history of status changes. Built with ASP.NET Core 8 and EF Core (SQLite).

## Why this project

Job hunting generates a lot of scattered state: spreadsheets, emails, sticky notes. This API models the process properly — each application has a status (`Applied`, `PhoneScreen`, `Interviewing`, `OfferReceived`, `Rejected`, `Withdrawn`), and every status change is recorded with a timestamp and optional note, so you can see the full timeline for any application. A stats endpoint reports response rate, interview rate, and offer rate across all applications.

## Tech stack

- ASP.NET Core 8 Web API (controllers)
- Entity Framework Core 8 with SQLite
- Swagger / OpenAPI (via Swashbuckle) for interactive API docs
- xUnit for unit tests, using EF Core's in-memory provider for fast, isolated service-layer tests
- GitHub Actions CI (build + test on every push/PR)

## Project structure

```
JobApplicationTracker/
├── src/JobApplicationTracker.Api/
│   ├── Controllers/        # HTTP endpoints
│   ├── Services/           # Business logic (status transition rules, stats)
│   ├── Data/                # EF Core DbContext
│   ├── Models/              # Entities
│   ├── Dtos/                 # Request/response contracts
│   └── Program.cs
├── tests/JobApplicationTracker.Tests/
└── .github/workflows/ci.yml
```

## Getting started

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/ATOUIYakoub/JobApplicationTracker
cd JobApplicationTracker
dotnet restore
dotnet run --project src/JobApplicationTracker.Api
```

The API will start on `https://localhost:<port>` (check the console output for the exact port) and creates a local `jobtracker.db` SQLite file on first run — no setup needed. Open `/swagger` in the browser for interactive docs.

Run the tests:

```bash
dotnet test
```

## API overview

| Method | Route                              | Description                                              |
| ------ | ---------------------------------- | -------------------------------------------------------- |
| GET    | `/api/jobapplications`             | List all applications (optional `?status=` filter)       |
| GET    | `/api/jobapplications/{id}`        | Get one application, including status history            |
| POST   | `/api/jobapplications`             | Create a new application (starts as `Applied`)           |
| PUT    | `/api/jobapplications/{id}`        | Update company/role/notes/etc.                           |
| PATCH  | `/api/jobapplications/{id}/status` | Move to a new status (validated transition)              |
| DELETE | `/api/jobapplications/{id}`        | Delete an application                                    |
| GET    | `/api/jobapplications/stats`       | Summary stats: response rate, interview rate, offer rate |

### Status rules

Status moves forward through the pipeline (`Applied → PhoneScreen → Interviewing → OfferReceived`), or into a terminal state (`Rejected` / `Withdrawn`) from any active status. Once in a terminal state, an application can't be reopened — this is enforced in `StatusTransitionRules` and covered by unit tests.

## Possible extensions

- Authentication (per-user application lists)
- A minimal frontend (Blazor or a static SPA) consuming the API
- Reminders/notifications for stale applications
- EF Core migrations instead of `EnsureCreated()` if the schema needs to evolve over time
