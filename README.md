# SmartDesk

SmartDesk is an AI-powered ticketing system for smarter ticket classification, faster response drafting, SLA tracking, routing, and escalation.

## Projects

| Folder | Project Name | Purpose | Tech |
| --- | --- | --- | --- |
| `smartdesk-web` | `SmartDesk.Web` | Frontend application | React + TypeScript + Vite |
| `smartdesk-api` | `SmartDesk.Api` | Backend API and orchestration | ASP.NET Core Web API |
| `smartdesk-api/src/SmartDesk.Domain` | `SmartDesk.Domain` | Core entities and business rules | C# class library |
| `smartdesk-api/src/SmartDesk.Application` | `SmartDesk.Application` | Use cases and application services | C# class library |
| `smartdesk-api/src/SmartDesk.Infrastructure` | `SmartDesk.Infrastructure` | Database, EF Core, external service integrations | C# class library |
| `smartdesk-api/src/SmartDesk.Contracts` | `SmartDesk.Contracts` | Request/response DTOs and API contracts | C# class library |
| `smartdesk-ai` | `SmartDesk.AI` | AI classification, draft replies, and RAG | Python + FastAPI |
| `smartdesk-database` | `SmartDesk.Database` | SQL schema, seed data, migrations, diagrams | SQL |
| `smartdesk-infra` | `SmartDesk.Infra` | Docker, environment files, local setup scripts | Docker |
| `smartdesk-shared` | `SmartDesk.Shared` | OpenAPI specs and shared API contracts | JSON/YAML/Markdown |
| `smartdesk-docs` | `SmartDesk.Docs` | Architecture, API design, AI design, demo flow | Markdown |

## Local Ports

| Service | Port |
| --- | --- |
| React frontend | `3000` |
| .NET API | `5000` |
| Python AI service | `8000` |
| SQL Server | `1433` |

## Recommended VS Code Flow

Open `SmartDesk.code-workspace` in VS Code. This workspace includes all SmartDesk project folders.

## Run Locally

Start the three services in separate terminals.

### 1. Python AI service

```bash
cd smartdesk-ai
python3 -m venv .venv
source .venv/bin/activate
pip install -r requirements.txt
uvicorn app.main:app --host 0.0.0.0 --port 8000
```

Health check: `http://localhost:8000/health`

### 2. .NET API

```bash
cd smartdesk-api
dotnet run --project src/SmartDesk.Api --no-launch-profile --urls http://localhost:5000
```

Health check: `http://localhost:5000/health`

The API stores demo data in `smartdesk-api/src/SmartDesk.Api/App_Data/tickets.json`.

### 3. React portal

```bash
cd smartdesk-web
npm install
npm run dev
```

Open: `http://localhost:3000`

You can also use the helper scripts in `smartdesk-infra/scripts`.

## Core Demo Flow

1. Create a support ticket.
2. Store the ticket through the .NET API.
3. Request AI category and draft reply from the Python AI service.
4. Update ticket SLA, AI metadata, assignment, and audit trail.
5. Show everything in the React dashboard and ticket detail view.
