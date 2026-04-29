# Employee API - CQRS + Minimal API

## Context

This implementation was built as a follow-up to a technical interview.

After the coding round, I revisited the problem to improve:

- CQRS structure using MediatR
- API endpoint behavior and HTTP status codes
- State consistency across create, update, and delete operations
- Aggregate calculations (total hours and total cost)

The goal was to produce a clean, testable backend that reflects how I would approach the problem with more time and clarity.

---

## Overview

This project is a .NET 9 Minimal API for employee management, built using CQRS with MediatR, FluentValidation, and a JSON-based datastore.

It supports employee CRUD operations, aggregate payroll endpoints, and automated tests covering both unit-level logic and API behavior.

---

## Tech Stack

- .NET 9
- ASP.NET Core Minimal API
- MediatR (CQRS pattern)
- FluentValidation (request validation)
- AutoMapper (DTO to domain mapping)
- LowDb.Net (JSON file persistence)
- xUnit, Moq, WebApplicationFactory (testing)

---

## SOLID Principles

- **Single Responsibility Principle**  
  Handlers, validators, and middleware each handle a single concern.

- **Open/Closed Principle**  
  New features are added via new commands/queries without modifying existing code.

- **Liskov Substitution Principle**  
  The `IDataService` abstraction allows different implementations (e.g., LowDb or an alternative data store) to be substituted without affecting handler behavior, as long as they adhere to the same contract.

- **Interface Segregation Principle (partial)**  
  Data access is abstracted but can be further refined into smaller interfaces for more granular responsibilities.

- **Dependency Inversion Principle**  
  Handlers depend on the `IDataService` abstraction rather than concrete implementations, and dependencies are injected via the application's DI container.

---

## Project Structure

- `APITest/Program.cs`  
  Application setup, dependency injection, middleware, and endpoint mapping

- `APITest/Features/Employees`  
  CQRS commands, queries, handlers, DTOs, validators, and mapping profiles

- `APITest/Features/Common/Behaviors/ValidationBehavior.cs`  
  MediatR pipeline behavior for validation

- `APITest/Services`  
  Data access abstraction (`IDataService`) and LowDb implementation

- `APITest/Models`  
  Core domain models (`Employee`, `SampleDatabase`)

- `APITest.Tests`  
  Unit tests and API behavior tests

---

## API Endpoints

### Utility

- `GET /`  
  Health check endpoint

- `GET /db`  
  Returns raw database snapshot

### Read Endpoints (Queries)

- `GET /employees`  
  Retrieve all employees

- `GET /employees/{id}`  
  Retrieve a specific employee by ID

- `GET /employees/total-hours`  
  Returns total hours across all employees

- `GET /employees/total-cost`  
  Returns total payroll cost (sum of `hours * rate`)

### Write Endpoints (Commands)

- `POST /employees`  
  Creates a new employee  
  Returns `201 Created`

- `PUT /employees/{id}`  
  Updates an existing employee  
  Returns `200 OK` or `404 Not Found` if the employee does not exist

- `DELETE /employees/{id}`  
  Deletes an employee  
  Returns `204 No Content` or `404 Not Found` if the employee does not exist

---

## CQRS Implementation

This project separates read and write operations using MediatR.

### Commands (Write Operations)

- `CreateEmployeeCommand`
- `UpdateEmployeeCommand`
- `DeleteEmployeeCommand`

### Queries (Read Operations)

- `GetAllEmployeesQuery`
- `GetEmployeeByIdQuery`
- `GetTotalHoursQuery`
- `GetTotalCostQuery`

Each command or query is handled by a dedicated handler under `Features/Employees`, ensuring separation of concerns and testability.

---

## Validation and Error Handling

- Validation is implemented using FluentValidation:
  - `CreateEmployeeCommandValidator`
  - `UpdateEmployeeCommandValidator`

- Validation is executed through a MediatR pipeline behavior before handlers are invoked.

- Global exception handling in `Program.cs` maps errors to HTTP responses:
  - Validation and argument errors -> `400 Bad Request`
  - Missing resources (`InvalidOperationException`) -> `404 Not Found`
  - Unhandled exceptions -> `500 Internal Server Error`

---

## Key Behaviors Verified

- POST /employees returns `201 Created` and persists the employee
- PUT /employees/{id} updates existing employees and returns `404 Not Found` when applicable
- DELETE /employees/{id} removes employees from the data store
- Aggregate endpoints (`total-hours`, `total-cost`) correctly reflect state changes after create, update, and delete operations

---

## Prerequisites

- .NET SDK 9.0 or later

Verify installation:

```bash
dotnet --info
```
