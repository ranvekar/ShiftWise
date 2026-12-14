# ShiftWise — Employee Shift Planner

[![.NET CI](https://github.com/ranvekar/ShiftWise/actions/workflows/dotnet.yml/badge.svg)](https://github.com/ranvekar/ShiftWise/actions/workflows/dotnet.yml)

An ASP.NET Core Web API for managing employees, shifts and employee
assignments. The application prevents employees from being assigned
to overlapping shifts.

This is a personal portfolio project developed incrementally, with
a focus on business rules, API design, persistence and automated tests.

## Technology

- C# and .NET 10.
- ASP.NET Core controller-based Web API.
- Entity Framework Core with SQLite.
- xUnit automated tests.

## Implemented features

- Create and retrieve employees.
- Create and retrieve shifts.
- Validate that a shift ends after it starts.
- Assign employees to shifts.
- Reject duplicate and overlapping assignments.
- Retrieve assignments for a shift.
- Persist employees, shifts and assignments across application restarts.
- React/TypeScript schedule overview.
- Date-range filtering with validation.
- Loading, error and empty states.
- Responsive schedule table.
- Create shifts through the React interface with start and end validation.
- View all shifts with automatic list refresh after creation.

## Scheduling rules

Two shifts overlap when:

```csharp
first.Start < second.End && second.Start < first.End
```

For an employee assigned from 08:00 to 16:00:

| Proposed shift | Result |
|---|---|
| 14:00–22:00 | Rejected: overlap |
| 09:00–12:00 | Rejected: overlap |
| 16:00–22:00 | Allowed: no overlap |

Full timestamps support overnight shifts. Times include UTC offsets.
Minimum rest periods and time-zone-based scheduling are not implemented.

## Run locally

Prerequisite: .NET 10 SDK.

Clone and enter the repository:

```bash
git clone https://github.com/ranvekar/ShiftWise.git
cd ShiftWise
dotnet restore
```

Install the EF Core CLI if it is not already available:

```bash
dotnet tool install --global dotnet-ef --version "10.0.*"
```

On Linux, ensure `$HOME/.dotnet/tools` is in your PATH.

Apply database migrations:

```bash
dotnet ef database update \
  --project src/ShiftWise.Api \
  --startup-project src/ShiftWise.Api
```

Start the API:

```bash
dotnet run --project src/ShiftWise.Api -- --urls http://localhost:5080
```

The database is created as `shiftwise.db` in the API project's content
directory. Database files are excluded from Git. New databases are empty.

## Run the frontend

Prerequisite: Node.js 24 with npm.

Start the API from the repository root:

```bash
dotnet run --project src/ShiftWise.Api -- --urls http://localhost:5174
```

In a second terminal:

```bash
cd src/shiftwise-web
npm ci
npm run dev
```

Open http://localhost:5173.

During development, Vite forwards `/api` requests to the backend on
port 5174. Both applications must be running.

The interface displays dates in the browser's local time zone and
converts filter inputs to UTC when calling the API.

Validate the frontend:

```bash
npm run build
npm run lint
```

Production hosting for the frontend and API is not yet configured.

## API endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/employees` | List employees |
| GET | `/api/employees/{id}` | Retrieve an employee |
| POST | `/api/employees` | Create an employee |
| GET | `/api/shifts` | List shifts |
| GET | `/api/shifts/{id}` | Retrieve a shift |
| POST | `/api/shifts` | Create a shift |
| GET | `/api/shifts/{shiftId}/assignments` | List a shift's assignments |
| POST | `/api/shifts/{shiftId}/assignments` | Assign an employee |
| DELETE | `/api/shifts/{shiftId}/assignments/{assignmentId}` | Remove an assignment |
| GET | `/api/shifts/{shiftId}/available-employees` | List employees without conflicting assignments |
| GET | `/api/schedule` | List assignments with employee names and shift times |

Responses include:

- `200 OK` for successful reads.
- `201 Created` for successful creation.
- `400 Bad Request` for invalid request data.
- `404 Not Found` for missing employees or shifts.
- `409 Conflict` for duplicate or overlapping assignments.

### Schedule date filtering

`GET /api/schedule` accepts optional `from` and `to` timestamps.

- Supply both parameters or neither.
- `to` must be after `from`.
- Results include shifts that overlap the requested interval.
- Shifts ending exactly at `from` or starting exactly at `to` are excluded.
- Without parameters, all assignments are returned.
- Filtering currently happens in memory.

Example:

```bash
curl --get http://localhost:5174/api/schedule \
  --data-urlencode "from=2026-12-07T00:00:00+01:00" \
  --data-urlencode "to=2026-12-08T00:00:00+01:00"

## Example workflow

Create an employee:

```bash
curl -i -X POST http://localhost:5080/api/employees \
  -H "Content-Type: application/json" \
  -d '{"name":"Anna"}'
```

Create a shift:

```bash
curl -i -X POST http://localhost:5080/api/shifts \
  -H "Content-Type: application/json" \
  -d '{
    "start":"2026-12-07T08:00:00+01:00",
    "end":"2026-12-07T16:00:00+01:00"
  }'
```

Assign the employee using the IDs returned above.
For example, if both IDs are 1:

```bash
curl -i -X POST http://localhost:5080/api/shifts/1/assignments \
  -H "Content-Type: application/json" \
  -d '{"employeeId":1}'
```

## Tests

Run from the repository root:

```bash
dotnet test
```

Tests cover overlap scenarios and rejection without saving an invalid
assignment. The database service test uses a separate in-memory SQLite
database.

HTTP integration tests cover employee creation, retrieval through the Location header, and rejection of blank names without saving data. Concurrent-request tests are not yet implemented. The HTTP test host also applies database migrations to a fresh temporary SQLite database.

HTTP integration tests also cover assigning an employee to overlapping shifts: the API returns 409 Conflict, preserves the original assignment, and does not save the rejected assignment.

## Project structure

- `src/ShiftWise.Api/Controllers`: HTTP endpoints.
- `src/ShiftWise.Api/Models`: entities and request models.
- `src/ShiftWise.Api/Services`: scheduling rules and assignment logic.
- `src/ShiftWise.Api/Data`: EF Core database context and relationships.
- `src/ShiftWise.Api/Migrations`: database schema migrations.
- `tests/ShiftWise.Api.Tests`: automated tests.

## Current limitations and planned improvements

- Backend API only; a React/TypeScript interface is planned.
- Authentication and authorization are not implemented.
- Overlap checking currently loads an employee's assigned shifts into memory.
- Concurrent assignment behavior and SQLite lock handling need testing.
- Employee availability, staffing requirements and weekly views are planned.