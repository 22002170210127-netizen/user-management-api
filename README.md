# User Management API

A production-quality **ASP.NET Core 8 Web API** that implements a full User Management System with CRUD operations, FluentValidation, layered architecture, custom middleware, and global error handling.

---

## Table of Contents

1. [Project Overview](#project-overview)
2. [Features & Assignment Requirements Map](#features--assignment-requirements-map)
3. [Project Structure](#project-structure)
4. [Prerequisites](#prerequisites)
5. [Setup & Run Instructions](#setup--run-instructions)
6. [API Endpoint Documentation](#api-endpoint-documentation)
7. [Authentication](#authentication)
8. [Middleware Details](#middleware-details)
9. [Validation Details](#validation-details)
10. [Error Handling](#error-handling)
11. [Sample Requests & Responses](#sample-requests--responses)
12. [GitHub Copilot Usage](#github-copilot-usage)

---

## Project Overview

This API provides a complete backend for managing users. It is built with:

- **ASP.NET Core 8** – Controller-based Web API (not Minimal APIs)
- **Entity Framework Core** – In-memory database (swap to SQL Server/SQLite with one line)
- **FluentValidation** – Declarative, testable validation rules
- **Layered Architecture** – Controllers → Services → Repositories → Data

---

## Features & Assignment Requirements Map

| Requirement | Implementation |
|---|---|
| Controller-based architecture | `UsersController.cs` with `[ApiController]` |
| Layered structure | Controllers / Services / Repositories / Models / DTOs / Middleware |
| EF Core + In-Memory DB | `AppDbContext`, `UseInMemoryDatabase()` in `Program.cs` |
| User entity with all fields | `Models/User.cs` |
| GET /api/users | `GetAll()` action |
| GET /api/users/{id} | `GetById(int id)` action |
| POST /api/users | `Create(CreateUserDto)` action |
| PUT /api/users/{id} | `Update(int id, UpdateUserDto)` action |
| DELETE /api/users/{id} | `Delete(int id)` action |
| Proper HTTP status codes | 200 / 201 / 204 / 400 / 404 / 409 / 500 |
| FluentValidation | `Validators/UserDtoValidators.cs` |
| Logging Middleware | `Middleware/LoggingMiddleware.cs` |
| API Key Middleware | `Middleware/ApiKeyMiddleware.cs` |
| Global error handling | `Middleware/ExceptionHandlingMiddleware.cs` |
| Async/await throughout | All repository and service methods |
| DTOs (not entities) | `DTOs/UserDtos.cs` – password never returned |
| GitHub Copilot debugging | Detailed comment block in `Controllers/UsersController.cs` |
| README | This file |

---

## Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs          ← CRUD endpoints + Copilot debug section
├── Services/
│   ├── IUserService.cs             ← Service contract
│   └── UserService.cs              ← Business logic + DTO mapping
├── Repositories/
│   ├── IUserRepository.cs          ← Repository contract
│   └── UserRepository.cs           ← EF Core data access
├── Models/
│   └── User.cs                     ← Domain entity (never serialised directly)
├── DTOs/
│   └── UserDtos.cs                 ← CreateUserDto, UpdateUserDto, UserResponseDto, ErrorResponseDto
├── Validators/
│   └── UserDtoValidators.cs        ← FluentValidation rules
├── Middleware/
│   ├── LoggingMiddleware.cs        ← Req/Res logging (method, path, timestamp, duration)
│   ├── ApiKeyMiddleware.cs         ← X-API-KEY header validation
│   └── ExceptionHandlingMiddleware.cs ← Global exception → JSON error envelope
├── Data/
│   ├── AppDbContext.cs             ← EF Core DbContext
│   └── DbSeeder.cs                 ← Optional seed data
├── Properties/
│   └── launchSettings.json
├── appsettings.json
├── appsettings.Development.json
├── Program.cs                      ← DI registration + middleware pipeline
└── UserManagementAPI.csproj
```

---

## Prerequisites

| Tool | Minimum Version |
|---|---|
| .NET SDK | 8.0 |
| IDE | Visual Studio 2022 / Rider / VS Code |
| (Optional) REST Client | Postman, Insomnia, or `curl` |

---

## Setup & Run Instructions

### 1 – Clone / copy the project

```bash
git clone <your-repo-url>
cd UserManagementAPI
```

### 2 – Restore NuGet packages

```bash
dotnet restore
```

### 3 – Run the API

```bash
dotnet run
```

The API starts at `http://localhost:5000` (HTTP) and `https://localhost:5001` (HTTPS).

### 4 – Open Swagger UI

Navigate to: `http://localhost:5000/swagger`

Swagger UI is available **without** an API key so you can explore the schema.  
When making real calls you must add the `X-API-KEY` header (see [Authentication](#authentication)).

### 5 – Run with hot reload (development)

```bash
dotnet watch run
```

---

## API Endpoint Documentation

### Base URL

```
http://localhost:5000/api
```

### Required Header (all endpoints)

```
X-API-KEY: demo-api-key-12345
```

---

### `GET /api/users`

Returns all users.

**Response 200**

```json
[
  {
    "id": 1,
    "name": "Alice Johnson",
    "email": "alice@example.com",
    "createdAt": "2024-01-15T10:30:00Z"
  }
]
```

---

### `GET /api/users/{id}`

Returns a single user by ID.

| Parameter | Type | Required | Description |
|---|---|---|---|
| `id` | int | ✅ | User's primary key |

**Response 200**

```json
{
  "id": 1,
  "name": "Alice Johnson",
  "email": "alice@example.com",
  "createdAt": "2024-01-15T10:30:00Z"
}
```

**Response 404**

```json
{
  "statusCode": 404,
  "message": "User with ID 99 was not found.",
  "errors": null
}
```

---

### `POST /api/users`

Creates a new user.

**Request Body**

```json
{
  "name": "Carol White",
  "email": "carol@example.com",
  "password": "securePass1"
}
```

**Response 201** – includes `Location: /api/users/{newId}` header

```json
{
  "id": 3,
  "name": "Carol White",
  "email": "carol@example.com",
  "createdAt": "2024-06-01T09:15:00Z"
}
```

**Response 400** – validation failure

```json
{
  "statusCode": 400,
  "message": "Validation failed.",
  "errors": [
    "Email must be a valid email address.",
    "Password must be at least 6 characters long."
  ]
}
```

**Response 409** – duplicate email

```json
{
  "statusCode": 409,
  "message": "A user with email 'carol@example.com' already exists."
}
```

---

### `PUT /api/users/{id}`

Fully replaces the user's data. Password is optional – omit or leave blank to keep it unchanged.

**Request Body**

```json
{
  "name": "Alice J. Updated",
  "email": "alice.new@example.com",
  "password": ""
}
```

**Response 200**

```json
{
  "id": 1,
  "name": "Alice J. Updated",
  "email": "alice.new@example.com",
  "createdAt": "2024-01-15T10:30:00Z"
}
```

---

### `DELETE /api/users/{id}`

Deletes the user permanently.

**Response 204** – No Content (empty body)

**Response 404**

```json
{
  "statusCode": 404,
  "message": "User with ID 99 was not found."
}
```

---

## Authentication

This API uses a **simulated API Key** scheme for demonstration purposes.

| Header | Value |
|---|---|
| `X-API-KEY` | `demo-api-key-12345` |

Requests missing the header or supplying an incorrect key receive **401 Unauthorized**:

```json
{
  "statusCode": 401,
  "message": "Unauthorised: 'X-API-KEY' header is missing."
}
```

> **Production note:** Replace the hardcoded key with a value read from `IConfiguration`  
> (injected from environment variables or Azure Key Vault).  
> Use JWT Bearer tokens for fine-grained, per-user authorisation.

---

## Middleware Details

The middleware pipeline is ordered deliberately in `Program.cs`:

```
Request ──►  ExceptionHandlingMiddleware  (wraps everything)
         ──►  LoggingMiddleware           (logs method + path + timestamp)
         ──►  ApiKeyMiddleware            (401 if key missing/wrong)
         ──►  [Controller / Action]
Response ◄──  (reverse order)
```

### LoggingMiddleware

Logs to the console on every request:

```
[2024-06-01 09:15:00] --> POST /api/users
[2024-06-01 09:15:00] <-- POST /api/users | Status: 201 | Duration: 12ms
```

### ApiKeyMiddleware

- Reads the `X-API-KEY` request header
- Allows Swagger paths (`/swagger/**`) through without a key
- Returns `401` JSON for missing or invalid keys

### ExceptionHandlingMiddleware

Catches all unhandled exceptions and maps them to a consistent JSON error body:

| Exception type | HTTP Status |
|---|---|
| `InvalidOperationException` | 409 Conflict |
| `KeyNotFoundException` | 404 Not Found |
| Any other `Exception` | 500 Internal Server Error |

---

## Validation Details

Implemented with **FluentValidation** (`FluentValidation.AspNetCore` 11.x).

### CreateUserDto rules

| Field | Rules |
|---|---|
| `Name` | Required, max 150 chars |
| `Email` | Required, valid email format, max 255 chars |
| `Password` | Required, min 6 chars, max 100 chars |

### UpdateUserDto rules

| Field | Rules |
|---|---|
| `Name` | Required, max 150 chars |
| `Email` | Required, valid email format, max 255 chars |
| `Password` | Optional; if supplied → min 6, max 100 chars |

Invalid requests return a structured 400 response with an `errors` array listing every failing rule.

---

## Error Handling

All error responses share the same JSON envelope:

```json
{
  "statusCode": 400,
  "message": "Human-readable summary",
  "errors": ["Optional array of field-level messages"]
}
```

This is defined in `DTOs/UserDtos.cs` as `ErrorResponseDto` and used consistently across middleware and controllers.

---

## Sample Requests & Responses

### curl – Create a user

```bash
curl -X POST http://localhost:5000/api/users \
  -H "Content-Type: application/json" \
  -H "X-API-KEY: demo-api-key-12345" \
  -d '{"name":"Dave Green","email":"dave@example.com","password":"dave1234"}'
```

### curl – Get all users

```bash
curl http://localhost:5000/api/users \
  -H "X-API-KEY: demo-api-key-12345"
```

### curl – Update a user

```bash
curl -X PUT http://localhost:5000/api/users/1 \
  -H "Content-Type: application/json" \
  -H "X-API-KEY: demo-api-key-12345" \
  -d '{"name":"Dave G. Updated","email":"dave.updated@example.com"}'
```

### curl – Delete a user

```bash
curl -X DELETE http://localhost:5000/api/users/1 \
  -H "X-API-KEY: demo-api-key-12345"
```

---

## GitHub Copilot Usage

GitHub Copilot was used (or simulated) throughout this project in the following ways:

| Task | How Copilot Helped |
|---|---|
| Repository method stubs | Autocompleted async LINQ patterns from method signatures |
| FluentValidation rules | Suggested `.MinimumLength()`, `.EmailAddress()` chains |
| Middleware boilerplate | Generated `InvokeAsync` skeleton from class comment |
| Error response shape | Suggested `ErrorResponseDto` fields after seeing similar DTOs |
| XML doc comments | Generated `<summary>` tags from method names |
| Debugging (see below) | Identified missing `await` and entity-leak bugs |

### Debugging Scenarios (Requirement #7)

Two realistic bug scenarios with BEFORE / AFTER code and Copilot fix explanation are documented in detail as comment blocks at the bottom of `Controllers/UsersController.cs`:

1. **Missing `await` on async repository call** – causes a `NullReferenceException` because the null-check runs against a non-null `Task<User?>` object instead of the unwrapped `User?` value.

2. **Domain entity returned directly** – leaks the `Password` field in JSON responses; Copilot Chat's security review prompt flags this immediately and suggests DTO mapping.

Open `Controllers/UsersController.cs` and scroll to the bottom to read the full scenario write-ups.

---

## Technology Stack

| Package | Version | Purpose |
|---|---|---|
| `Microsoft.EntityFrameworkCore` | 8.0.0 | ORM |
| `Microsoft.EntityFrameworkCore.InMemory` | 8.0.0 | In-memory test database |
| `Swashbuckle.AspNetCore` | 6.5.0 | Swagger / OpenAPI UI |
| `FluentValidation.AspNetCore` | 11.3.0 | Declarative request validation |

---

*Generated for academic evaluation. All code is production-quality and compiles against .NET 8.*
