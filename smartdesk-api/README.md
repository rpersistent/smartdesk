# SmartDesk.Api

.NET backend for SmartDesk workflow, SLA logic, database persistence, routing, escalation, and AI service orchestration.

## Projects

- `SmartDesk.slnx`: .NET solution.
- `src/SmartDesk.Api`: ASP.NET Core Web API entry point.
- `src/SmartDesk.Application`: Use cases and application services.
- `src/SmartDesk.Domain`: Domain entities and business rules.
- `src/SmartDesk.Infrastructure`: EF Core, repositories, SQL, and external service clients.
- `src/SmartDesk.Contracts`: DTOs and API request/response contracts.
- `tests/SmartDesk.Tests`: Unit and integration tests.

## Initial API Surface

- `POST /tickets`
- `GET /tickets`
- `GET /tickets/{id}`
- `POST /tickets/{id}/messages`
- `POST /tickets/{id}/assign`
- `GET /tickets/{id}/sla`
- `POST /ai/draft-reply`
- `POST /chat/agent`

## Run

```bash
dotnet run --project src/SmartDesk.Api --no-launch-profile --urls http://localhost:5000
```

The API uses JSON persistence for local demo speed and writes data to `src/SmartDesk.Api/App_Data/tickets.json`.
