# Coding Exercise — ASP.NET Core Minimal API

## Overview

You are given a partially implemented ASP.NET Core Minimal API built with .NET 9 and the CQRS pattern via MediatR. Your task is to extend it by implementing **6 missing endpoints**.

You have **1 hour** to complete the exercise.

---

## Required Tools

Install all of the following before you begin. The project will not build without them.

| Tool | Minimum Version | Download |
|---|---|---|
| **.NET SDK** | 9.0 | https://dotnet.microsoft.com/download/dotnet/9.0 |
| **IDE / Editor** | any | See options below |
| **Git** | any | https://git-scm.com/downloads |

**Verify your SDK version:**
```bash
dotnet --version   # must return 9.x.x or higher
```

### IDE Options (pick one)

- **Visual Studio 2022** (v17.8 or later) — select the **ASP.NET and web development** workload during installation. https://visualstudio.microsoft.com/
- **Visual Studio Code** with the [C# Dev Kit extension](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit)
- **JetBrains Rider** (any recent version)

---

## Getting Started

1. Open a terminal in the `CodingExercise_API/` folder.
2. Restore packages and verify the project builds:
   ```bash
   dotnet restore APITest/APITest.csproj
   dotnet build  APITest/APITest.csproj
   ```
3. Run the API:
   ```bash
   dotnet run --project APITest/APITest.csproj
   ```
4. Open Swagger UI at **http://localhost:5001/swagger** to explore the existing endpoints and test your work.

---

## Project Overview

The project uses:
- **ASP.NET Core Minimal API** — endpoints are registered in `Program.cs`
- **MediatR** — the CQRS library already wired up; each feature has a request record and a handler class
- **LowDb** — a lightweight JSON file-based database backed by `sample-db.json`

Browse the existing code in `Features/Database/Queries/` to understand the pattern before you start.

### Employee Model

```
Id    : int
Name  : string
Email : string
Hours : int
Rate  : decimal
```

### What is already working

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/` | Health check — returns API status |
| GET | `/db` | Returns the full database document |

---

## Your Task

Implement the following 6 endpoints. For each one you will need to add the appropriate CQRS request/handler and register the endpoint in `Program.cs`.

---

### 1 — List all employees

```
GET /employees
```

- Returns all employee records as an array.
- Returns `200 OK` on success.

---

### 2 — Add an employee

```
POST /employees
```

- Accepts a JSON body with the employee's `name`, `email`, `hours`, and `rate`.
- Returns `201 Created` with the newly created employee, including its server-assigned `id`.

---

### 3 — Update an employee

```
PUT /employees/{id}
```

- Accepts a JSON body with updated values for `name`, `email`, `hours`, and/or `rate`.
- Returns `204 No Content` on success.
- Returns `404 Not Found` if no employee with that `id` exists.

---

### 4 — Delete an employee

```
DELETE /employees/{id}
```

- Returns `204 No Content` on success.
- Returns `404 Not Found` if no employee with that `id` exists.

---

### 5 — Total hours

```
GET /employees/total-hours
```

- Returns a single number representing the **sum of `hours`** across all employee records.

---

### 6 — Total cost

```
GET /employees/total-cost
```

- Returns a single number representing the **sum of `hours × rate`** across all employee records.

---

## Verification

### Automated Tests

Once you have a **fresh** debug instance running (`dotnet run --project APITest/APITest.csproj`), build and run the automated test suite, located in the CodingExercise_API folder:

```bash
CodingExercise_API\UnitTest.exe
```

The test runner hits every endpoint in sequence and prints `[PASS]` or `[FAIL]` for each case. All tests must pass before you submit.

> **Important:** The tests mutate data (create, update, delete). Always start from a clean run of the API against the original `sample-db.json` to get consistent results.

### Manual Smoke Test

You can also test individual endpoints using Swagger UI at **http://localhost:5001/swagger**:

- [ ] `POST /employees` — creates a new employee and returns `201` with a generated `id`
- [ ] `GET /employees` — returns an array of employees with `200`
- [ ] `PUT /employees/{id}` — updates the employee and returns `204`
- [ ] `PUT /employees/999` — returns `404`
- [ ] `DELETE /employees/{id}` — removes the employee and returns `204`
- [ ] `DELETE /employees/999` — returns `404`
- [ ] `GET /employees/total-hours` — returns a number
- [ ] `GET /employees/total-cost` — returns a number

Good luck!
