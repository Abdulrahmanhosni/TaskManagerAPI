# TaskManager API

A RESTful Web API for managing personal tasks, built with **ASP.NET Core
on .NET 10** and **Entity Framework Core**. Each user registers, logs in
with JWT, and manages only their own tasks (create, list with filtering
and pagination, update, delete).

The project focuses on clean layering, secure authentication, and
testable business logic. The current release supports personal task
management; team administration and password recovery are planned for
future versions.

## Tech Stack

  -----------------------------------------------------------------------
  Area                    Technology
  ----------------------- -----------------------------------------------
  Framework               ASP.NET Core Web API (.NET 10)

  Database                SQL Server via Entity Framework Core 10 (Code
                          First + Migrations)

  Authentication          JWT Bearer (HS256)

  Password hashing        BCrypt.Net-Next

  Object mapping          AutoMapper

  API docs                Swagger / OpenAPI with XML comments

  Tests                   xUnit + EF Core InMemory
  -----------------------------------------------------------------------

## Features

-   Register and login with BCrypt-hashed passwords and JWT tokens
-   Full task CRUD, protected by `[Authorize]`
-   **Per-user isolation:** every task query is scoped to the `UserId`
    from the token
-   Exact-match filtering by title and priority, with pagination
    (`PagedResult<T>`)
-   Input validation with Data Annotations (DTOs)
-   Centralized error handling and logging in `ExceptionMiddleware`
-   Restricted CORS configured from settings
-   [Postman collection and environment](./Postman/) included for API
    testing

## Architecture

    Request → ExceptionMiddleware → Authentication/Authorization → Controller → Service → AppDbContext → SQL Server

-   **Controllers** are thin: receive the request, call a service,
    return the result.
-   **Services** (`AuthService`, `TaskService`) hold the business logic
    and throw custom exceptions (`NotFoundException`,
    `UnauthorizedException`, `ConflictException`).
-   **ExceptionMiddleware** turns those exceptions into 404 / 401 / 409
    responses and logs them (warnings for expected errors, errors with
    stack trace for unexpected 500s).
-   **DTOs + AutoMapper** keep database entities separate from what the
    API exposes.

## Project Structure

    TaskManagerAPI/
    ├── TaskManagerAPI/
    │   ├── Controllers/        # AuthController, TasksController
    │   ├── Services/           # Business logic (interfaces + implementations)
    │   ├── Data/               # AppDbContext
    │   ├── Models/             # User, TaskItem, PagedResult<T>
    │   ├── DTOs/               # Request/response objects with validation rules
    │   ├── Middleware/         # ExceptionMiddleware
    │   ├── Exceptions/         # NotFound, Unauthorized, Conflict
    │   ├── Extensions/         # ClaimsPrincipal.GetUserId()
    │   ├── Settings/           # JwtSettings (validated at startup), CorsSettings
    │   ├── Mappings/           # AutoMapper profile
    │   ├── Migrations/         # EF Core migrations
    │   └── Program.cs
    ├── TaskManagerAPI.Tests/   # Unit tests
    └── Postman/                # Collection + environment

## Security Highlights

-   **Fail-fast configuration:** the app refuses to start if the JWT key
    is shorter than 32 characters or the issuer/audience are missing.
-   **Email normalization + unique index:** emails are trimmed and
    lowercased; a unique database index protects against concurrent
    duplicate registrations (returned as `409 Conflict`).
-   **No user enumeration:** login returns the same
    `Invalid email or password` message for an unknown email and a wrong
    password, and uses a dummy password hash for unknown emails to
    reduce timing differences.
-   **Ownership checks:** accessing another user's task returns `404`,
    so its existence is not revealed.
-   **Bounded inputs:** password 8--72 characters (BCrypt limit), field
    length limits, priority restricted to `Low`, `Medium`, `High`, and
    page size capped at 50.
-   **Secrets stay out of the repo:** `appsettings.json` contains
    placeholders only; real values go in `appsettings.Development.json`
    (git-ignored) or environment variables.

## Getting Started

### Prerequisites

-   [.NET 10 SDK](https://dotnet.microsoft.com/download)
-   SQL Server (local or remote)
-   EF Core tools: `dotnet tool install --global dotnet-ef` (or use
    *Update-Database* in Visual Studio's Package Manager Console)

### Setup

1.  **Clone the repository**

``` bash
git clone https://github.com/Abdulrahmanhosni/TaskManagerAPI.git
cd TaskManagerAPI/TaskManagerAPI
```

2.  **Create `appsettings.Development.json`** next to `appsettings.json`
    with your real values:

``` json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=TaskManagerDB;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "A_RANDOM_SECRET_AT_LEAST_32_CHARACTERS_LONG",
    "Issuer": "TaskManagerAPI",
    "Audience": "TaskManagerAPI",
    "ExpiryMinutes": 1440
  },
  "Cors": {
    "AllowedOrigins": [ "http://localhost:5500" ]
  }
}
```

> The placeholder key in `appsettings.json` is intentionally too short,
> so the app will not start until you provide a real key.

3.  **Apply the migrations**

``` bash
dotnet ef database update
```

4.  **Run the API**

``` bash
dotnet run
```

5.  **Open Swagger** at `https://localhost:{port}/swagger` (enabled in
    the Development environment)

![Swagger UI](./TaskManagerAPI/docs/Swagger.png)

## API Endpoints

### Auth

  -----------------------------------------------------------------------------------
  Method      Endpoint               Description            Auth     Responses
  ----------- ---------------------- ---------------------- -------- ----------------
  POST        `/api/auth/register`   Register a new user    No       201, 400, 409
                                                                     (email taken)

  POST        `/api/auth/login`      Login, returns         No       200, 400, 401
                                     `{ "token": "..." }`            
  -----------------------------------------------------------------------------------

### Tasks

  -----------------------------------------------------------------------------
  Method      Endpoint            Description         Auth     Responses
  ----------- ------------------- ------------------- -------- ----------------
  GET         `/api/tasks`        List tasks          Yes      200, 400, 401
                                  (filter +                    
                                  pagination)                  

  GET         `/api/tasks/{id}`   Get a task          Yes      200, 401, 404

  POST        `/api/tasks`        Create a task       Yes      201, 400, 401

  PUT         `/api/tasks/{id}`   Update a task       Yes      200, 400, 401,
                                                               404

  DELETE      `/api/tasks/{id}`   Delete a task       Yes      204, 401, 404
  -----------------------------------------------------------------------------

### Query parameters for `GET /api/tasks`

  Parameter      Type     Description
  -------------- -------- -----------------------------------------------
  `title`        string   Filter by exact title (max 100 chars)
  `priority`     string   Filter by priority: `Low`, `Medium` or `High`
  `pageNumber`   int      Page number, starting at 1 (default 1)
  `pageSize`     int      Items per page, 1--50 (default 10)

The response is a `PagedResult` with `data`, `totalCount`, `pageNumber`,
`pageSize` and `totalPages`.

## Authentication Flow

**1. Register**

``` json
POST /api/auth/register
{
  "name": "abdulrahman",
  "email": "abdulrahman@example.com",
  "password": "YourPassword123!"
}
```

**2. Login**

``` json
POST /api/auth/login
{
  "email": "abdulrahman@example.com",
  "password": "YourPassword123!"
}
```

**3. Authorize**

In Swagger, click **Authorize** and paste **only the token value**
(e.g. `eyJhbGciOiJIUzI1NiIs...`); Swagger adds the `Bearer` prefix
automatically. With Postman, the included collection saves the token
automatically after login.

## Running the Tests

``` bash
dotnet test
```

13 unit tests, all using a fresh EF Core InMemory database per test and
the real AutoMapper configuration (no SQL Server required). They cover:

-   Task retrieval, including missing tasks and tasks owned by another
    user
-   Pagination returning the correct page
-   Create setting `UserId` from the caller, not the request
-   Update and delete being rejected for other users' tasks
-   Registration normalizing and hashing, and rejecting duplicate emails
    (case-insensitive)
-   Login failing with the same message for wrong password and unknown
    email
-   The JWT containing the correct user id

> The InMemory provider does not enforce unique indexes, so the
> database-level uniqueness guarantee is intended to be covered later by
> integration tests against a real database.

## Roadmap

The current version focuses on personal task management. The following
features are planned and are **not implemented yet**:

### Next: Deployment

-   Deploy the current API to a free hosting platform.
-   Configure the production database and environment variables.
-   Verify the deployed endpoints and add the live API / Swagger URL
    here.

### Planned Features

-   **Admin & Team Management:** introduce Admin and Member roles,
    teams, and team-scoped task assignment. Admins will be able to
    create tasks for members of their teams, while access to other teams
    remains restricted.
-   **Forgot Password:** add a secure, time-limited password reset flow.

### Technical Improvements

-   Integration tests against a real SQL Server database.
-   Rate limiting on login.
-   Standardized `ProblemDetails` error responses.
-   Docker support and GitHub Actions CI.
