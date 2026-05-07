# Alert Management Api
A simple backend API built with C# and .NET for managing alerts, inspired by systems like public emergency notifications.

This project was originally submitted as a coding assignment. After the interview, I continued developing it to reflect what I would have built given more time, focusing on production readiness, observability, and DevOps practices.

<br/>

## Table of Contents
 
- [Releases](#releases)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [Architecture](#architecture)
- [API Reference](#api-reference)
- [Business Rules](#business-rules)
- [Observability](#observability)
- [Real-Time Events](#real-time-events)
- [Design Decisions](#design-decisions)
- [What I Left Out](#what-i-left-out)

<br/>

## Releases

This project has two versions, both available as tagged releases on GitHub.

### v1.0 - Initial Implementation
The original coding assignment submission.

### v2.0 - Improved Solution
Built after the interview to demonstrate what I would have done given more time.


<br/>

## Getting Started

### Prerequisites

- [Docker](https://www.docker.com/) and Docker Compose

That's it. No local .NET SDK or PostgreSQL installation required.

<br/>

### Run with Docker
 
```bash
git clone git@github.com:HeidiDragomir/alert-management-api.git
cd alert-management-api
docker-compose up --build
```
 
Docker will:
1. Start a PostgreSQL database
2. Wait until the database is healthy
3. Start the API and automatically apply migrations
The API is available at `http://localhost:8080`.

<br/>

> To see the original submission, check out the [v1.0 release](https://github.com/HeidiDragomir/alert-management-api/releases/tag/v1.0) which used in-memory storage and required no database or Docker.

<br/>

### Run locally (development)
 
If you prefer running the API locally against a Dockerized database:
 
```bash
# Start only the database
docker-compose up db
 
# Run the API locally
dotnet run
```

<br/>

## Project Structure

```
AlertManagementAPI/
├── wwwroot/                      # Browser client for testing real-time events
├── Application/
│   ├── DTOs/                     # Request and response contracts
│   ├── Interfaces/               # IAlertRepository abstraction
│   ├── Services/                 # Business logic orchestration
│   └── Validators/               # FluentValidation rules    
├── Controllers/                   
    ├── Middleware/               # Global exception handling          
├── Domain/
│   ├── Entities/                 # Alert entity with self-validating state
│   └── Enums/                    # AlertStatus enum
├── Infrastructure/
│   ├── Data/                     # ApplicationDbContext
│   ├── Repositories/             # PostgresAlertRepository
│   ├── Observability/            # Prometheus metrics definitions
│   └── SignalR/                  # AlertHub for real-time events
└── appsettings.json
├── Dockerfile
└── docker-compose.yml
└── Program.cs
```
<br/>

## Architecture
 
The project follows a simplified **Clean Architecture** approach with clear separation between layers:
 
```
HTTP Request
     │
     ▼
 Controller          – maps HTTP to service calls, returns status codes
     │
     ▼
 AlertService        – business logic, logging, metrics, real-time events
     │
     ▼
 IAlertRepository    – data access abstraction
     │
     ▼
 PostgreSQL           – persistent storage via EF Core
```
<br/>
 
**Key principle:** The `Alert` entity is self-validating, it controls its own state transitions and throws exceptions for invalid operations. The service layer handles rules that require querying the database, such as checking for existing published alerts in an area.

<br/>

## API Reference
 
| Method | Endpoint                    | Description              |
|--------|-----------------------------|--------------------------|
| GET    | `/api/alerts`               | Get all alerts           |
| GET    | `/api/alerts/{id}`          | Get a single alert       |
| POST   | `/api/alerts`               | Create a new alert       |
| POST   | `/api/alerts/{id}/publish`  | Publish an alert         |
| POST   | `/api/alerts/{id}/cancel`   | Cancel an alert          |
| GET    | `/health`                   | Full health status       |
| GET    | `/health/live`              | Liveness check           |
| GET    | `/health/ready`             | Readiness check (DB)     |
| GET    | `/metrics`                  | Prometheus metrics       |

<br/>

## Business Rules
 
- An alert is always created with status `Draft`
- `Draft` -> `Published` is allowed
- `Published` -> `Cancelled` is allowed
- A `Cancelled` alert cannot change status
- An already `Published` alert cannot be published again
- **Only one `Published` alert is allowed per area at a time**

The last rule is enforced at two levels:
- **Service layer** - returns a clear error message before attempting to save
- **Database level** - a partial unique index on `(Area, Status)` filtered to `Published` ensures data integrity even under concurrent requests

<br/>

## Observability
 
This project was built with SR's observability stack in mind (Grafana, structured logging, metrics).
 
 <br/>

### Structured Logging - Serilog
 
All logs are emitted as structured JSON, compatible with Grafana Loki:
 
```json
{"@t":"2026-05-06T10:00:00Z","Event":"AlertCreated","AlertId":"abc-123","Area":"Stockholm","Status":"Draft"}
{"@t":"2026-05-06T10:00:01Z","Event":"AlertPublished","AlertId":"abc-123","Area":"Stockholm","Status":"Published"}
{"@t":"2026-05-06T10:00:02Z","@l":"Warning","Event":"AlertPublishRejected","AlertId":"xyz-456","Area":"Stockholm","Reason":"Area already has an active published alert."}
```
 
Logged events:
- `AlertCreated`
- `AlertPublished`
- `AlertPublishRejected` (with reason)
- `AlertCancelled`
- `ResourceNotFound`
- `BusinessRuleViolation`
- `ValidationError`
- `UnhandledException`
- `DatabaseMigrationApplied` / `DatabaseMigrationFailed`

<br/>

### Metrics - Prometheus
 
Available at `/metrics`, readable by Grafana:
 
```
alerts_created_total{area="Stockholm"} 5
alerts_published_total{area="Stockholm"} 3
alerts_cancelled_total{area="Stockholm"} 1
alerts_publish_rejected_total{area="Stockholm"} 2
```
 
Metrics are labeled by `area`, making it possible to build per-area dashboards in Grafana.

<br/>

### Health Checks
 
| Endpoint        | Description                              |
|-----------------|------------------------------------------|
| `/health`       | Full JSON report including DB status     |
| `/health/live`  | API is running (no DB check)             |
| `/health/ready` | Database is reachable and ready          |
 
 <br/>

`/health/live` is used by Docker to determine whether to restart the container.

`/health/ready` is used to determine whether the API is ready to serve traffic.

<br/>

## Real-Time Events
 
When an alert changes status, a real-time event is pushed to all connected clients via **SignalR**.
 
| Event             | Triggered when         |
|-------------------|------------------------|
| `alert_created`   | A new alert is created |
| `alert_published` | An alert is published  |
| `alert_cancelled` | An alert is cancelled  |
 
 <br/>

### Test real-time events
 
Open `index.html` in a browser. Events will appear in the browser console as you interact with the API.
 
<br/>

## Design Decisions
 
**Domain-driven entity**

The `Alert` entity owns its state transitions. Calling `Publish()` or `Cancel()` on an invalid state throws immediately, preventing invalid data from reaching the database.
 
**Double protection on area uniqueness**

The business rule "only one published alert per area" is enforced both in the service layer (clear error message) and at the database level (partial unique index). The service check handles the common case cleanly; the database constraint protects against race conditions.
 
**PostgreSQL over SQL Server**

PostgreSQL is listed as part of SR's stack. I chose it specifically to learn and align with their environment.
 
**Metrics labeled by area**

Rather than simple counters, metrics include an `area` label. This allows Grafana dashboards to show per-area activity, which is directly relevant to a system that distributes alerts by geographic area.
 
**Auto-migration on startup**

`db.Database.Migrate()` runs at startup inside a try/catch, with structured logging for both success and failure. This keeps the deployment simple for a single-service system.

<br/>

## What I Left Out
 
These were intentionally omitted to keep the solution focused:
 
- **Authentication and authorization** - no API keys or JWT
- **Unit and integration tests** - would be the next priority
- **Ansible playbooks** - relevant for SR's infrastructure automation
- **Full Grafana + Loki stack** - metrics endpoint is Grafana-compatible but no dashboard is included
- **Concurrency handling** - optimistic locking or similar for high-throughput scenarios

<br/>

## Tech Stack
 
| Layer         | Technology                          |
|---------------|-------------------------------------|
| Runtime       | .NET 9, ASP.NET Core                |
| Database      | PostgreSQL, EF Core, Npgsql         |
| Logging       | Serilog, CompactJsonFormatter       |
| Metrics       | Prometheus (prometheus-net)         |
| Health checks | AspNetCore.HealthChecks.NpgSql      |
| Validation    | FluentValidation                    |
| Real-time     | SignalR                             |
| Container     | Docker, Docker Compose              |



<br/>

## 👩‍💻 Contact

Email: [@HeidiDragomir](heididragomir@gmail.com)

LinkedIn: [Marinela-Adelheid Dragomir](https://www.linkedin.com/in/heidi-dragomir/)

