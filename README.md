# Student Management System - ASP.NET Core Web API

This is a Student Management System API built with ASP.NET Core 10. It allows you to manage student records with full CRUD operations, secured behind JWT authentication.

Built as part of the Zest India Full Stack Developer technical assignment.

---

## Tech Stack

- **Backend**: ASP.NET Core 10 Web API
- **Database**: SQL Server (via Entity Framework Core)
- **Authentication**: JWT Bearer Tokens
- **Testing**: xUnit + Moq
- **Containerization**: Docker + Docker Compose

---

## Project Structure

```
src/
  StudentManagement.Core/           → Entities, DTOs, Interfaces, Services
  StudentManagement.Infrastructure/ → DbContext, Repositories, Token & Password services
  StudentManagement.Api/            → Controllers, Middleware, Program.cs

tests/
  StudentManagement.Tests/          → Unit tests for service layer
```

The project follows a **3-layer architecture**:
- **Controller Layer** → Handles HTTP requests
- **Service Layer** → Contains business logic
- **Repository Layer** → Talks to the database

---

## How to Run

### Option 1: Docker Compose (Easiest)

1. Copy the environment file:
   ```bash
   cp .env.example .env
   ```

2. Start everything:
   ```bash
   docker compose up --build
   ```

3. Open Swagger UI: [http://localhost:8080/swagger](http://localhost:8080/swagger)

That's it. Docker will set up SQL Server, run migrations, and seed data automatically.

---

### Option 2: Run Locally

**Requirements**: .NET 10 SDK, SQL Server running on localhost

1. Copy the environment file:
   ```bash
   cp .env.example .env
   ```

2. Update the connection string in `.env` if needed.

3. Restore tools and run migrations:
   ```bash
   dotnet tool restore
   dotnet tool run dotnet-ef database update \
     --project src/StudentManagement.Infrastructure \
     --startup-project src/StudentManagement.Api
   ```

4. Run the API:
   ```bash
   dotnet run --project src/StudentManagement.Api/StudentManagement.Api.csproj
   ```

5. Open Swagger UI: [http://localhost:5029/swagger](http://localhost:5029/swagger)

---

## Default Login Credentials

On first startup, the app seeds a default admin user:

| Field    | Value       |
|----------|-------------|
| Username | `admin`     |
| Password | `Admin@123` |

You can change these in the `.env` file (`Admin__Username`, `Admin__Password`).

---

## How to Use the API

1. Go to Swagger UI
2. Call `POST /api/auth/login` with the credentials above
3. Copy the `token` from the response
4. Click the **Authorize** button (top right), paste the token, and click **Authorize**
5. Now you can use all the Student CRUD endpoints:
   - `GET /api/students` — Get all students
   - `GET /api/students/{id}` — Get student by ID
   - `POST /api/students` — Add a new student
   - `PUT /api/students/{id}` — Update a student
   - `DELETE /api/students/{id}` — Delete a student

---

## Running Tests

```bash
dotnet test
```

This runs 8 unit tests that cover the StudentService business logic (create, read, update, delete, validation, not-found handling).

---

## Environment Variables

All sensitive values (passwords, JWT secret, etc.) are stored in the `.env` file and are **not committed to Git**. The `.env.example` file shows what variables are needed.

Key variables:
- `DB_PASSWORD` — SQL Server password
- `ConnectionStrings__DefaultConnection` — Full database connection string
- `Jwt__Secret` — JWT signing key (must be 32+ characters)
- `Admin__Password` — Default admin password

---

## Student Table Schema

| Column      | Type         | Description          |
|-------------|--------------|----------------------|
| Id          | int          | Auto-increment PK    |
| Name        | nvarchar(100)| Student full name    |
| Email       | nvarchar(100)| Unique email address |
| Age         | int          | Student age          |
| Course      | nvarchar(100)| Enrolled course      |
| CreatedDate | datetime2    | Record creation date |
