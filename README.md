# TADREEBCOM

**An internship platform API that connects university students with companies in Jordan.**

Students search and apply for training opportunities, companies post and manage them, and an admin moderates the whole platform. Built as a graduation project for the B.Sc. in Computer Science at Al-Balqa Applied University (2026), supervised by Dr. Isra Alqasrawi.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927)
![Auth](https://img.shields.io/badge/Auth-JWT-000000)
![Architecture](https://img.shields.io/badge/Architecture-Clean-2ea44f)

---

## Why it exists

Students waste time searching for field training across scattered channels, and companies have no organized way to receive and review trainees. TADREEBCOM gives both sides one place to publish, find, apply, review and track internships, with an admin who approves companies and listings before they go public.

## Features

**Student**
- Register, log in, view and update the profile, change password, delete the account
- Search internships by keyword, major, city and work type, with paging
- View internship and company details, and browse approved companies
- Apply for internships (up to 5 pending applications at a time) and track their status
- Withdraw a pending application
- Save and unsave internships; dashboard with application statistics

**Company**
- Register (the account waits for admin approval) and manage the company profile
- Post, edit, close, reopen and delete internships, with a seat capacity and an optional application deadline
- Review applicants, accept or reject them, and see their contact details

**Admin**
- Dashboard: totals, open internships, application breakdown, top majors in demand
- Approve, reject or delete companies; approve or reject internships
- Browse students and applications with filters
- Export students, companies, internships and applications as Excel-friendly CSV files

## Architecture

Clean Architecture with four projects. Dependencies point inward, so the business logic never depends on the database or the web framework.

```mermaid
flowchart LR
    API[Tadreebcom API] --> Application
    API --> Infrastructure
    Infrastructure --> Application
    Application --> Domain
    Infrastructure --> Domain
```

```
Tadreebcom.slnx
├── Domain/          Entities and enums (no dependencies)
├── Application/     Services, DTOs, validators, interfaces, error catalogs
├── Infrastructure/  EF Core, migrations, demo data seeder, JWT and BCrypt implementations
└── Tadreebcom/      API: controllers, middleware, composition root
```

- **No generic repository.** `IApplicationDbContext` is defined in Application and implemented by the EF Core `DbContext`, which is already a unit of work. Queries use `AsNoTracking` and project straight to DTOs.
- **Result pattern with [ErrorOr](https://github.com/amantinband/error-or).** Expected failures (not found, duplicate, capacity reached) are returned as values, not thrown. The API turns them into RFC 7807 Problem Details with a stable `code` field.
- **Plain services per feature**, with FluentValidation for every request that takes input.

## Tech stack

| Area | Choice |
|---|---|
| Framework | ASP.NET Core 10 Web API (C#) |
| Database | SQL Server with Entity Framework Core 10 (code first, snake_case naming) |
| Authentication | JWT bearer tokens, role-based authorization |
| Passwords | BCrypt (enhanced mode, work factor 12) |
| Validation | FluentValidation |
| Errors | ErrorOr, Problem Details, global exception handler |
| Docs | Built-in OpenAPI with the Scalar UI |
| Hardening | Rate limiting, CORS allow-list, request size limit, health check |

## Security

- Passwords are hashed with BCrypt; plain text is never stored or logged.
- JWT (HS256, 8 hours) carries the user id, email and role. Validation checks signature, issuer, audience and expiry.
- **Secure by default:** every endpoint requires a login unless it is explicitly marked `[AllowAnonymous]`.
- Roles are enforced twice: by `[Authorize(Roles = ...)]` on controllers and again inside each service.
- Every company query is scoped to its owner, so one company cannot read or change another company's data.
- Login returns the same error for a wrong password and an unknown email, and spends the same hashing time on both, so accounts cannot be enumerated.
- Rate limits: 10 requests per minute per IP on login and register, 5 per 15 minutes per user on password change and account deletion, and a general limit on everything else.
- CSV exports neutralize cells that start with `=`, `+`, `-` or `@` to prevent formula injection.
- Secrets live in user-secrets or environment variables, and the app refuses to start with missing or invalid settings.

## Business rules

- A company starts as `Pending` and cannot log in until an admin approves it.
- New internships start as `Pending` and become public only after admin approval. Editing a rejected internship resubmits it.
- Public search shows only approved or full internships of approved companies whose deadline has not passed (the deadline day is inclusive, in Jordan time).
- A student cannot apply twice to the same internship and can have at most 5 pending applications.
- Applications can only be decided while pending, and a decision is final.
- Accepting an application checks the seat capacity. When the last seat is taken the internship becomes `Full`. A `RowVersion` concurrency token makes sure two simultaneous approvals cannot exceed the capacity.
- An internship that already has applications cannot be deleted, only closed.
- Deleting a student account also removes their applications and releases the seats they held. A company with received applications cannot delete itself.

## API overview

Interactive documentation is available at `/scalar` while running in Development.

| Actor | Endpoints |
|---|---|
| Public | `POST /api/auth/register/student`, `POST /api/auth/register/company`, `POST /api/auth/login`, `GET /api/internships`, `GET /api/internships/{id}`, `GET /api/companies`, `GET /api/companies/{id}` |
| Student | `GET/PUT /api/students/me`, `GET /api/students/me/dashboard`, `POST /api/internships/{id}/applications`, `GET /api/applications/mine`, `GET /api/applications/mine/stats`, `DELETE /api/applications/{id}`, `GET /api/saved-internships`, `GET /api/saved-internships/count`, `PUT/DELETE /api/saved-internships/{id}` |
| Company | `GET/PUT /api/companies/me`, `GET /api/internships/mine`, `POST /api/internships`, `PUT/DELETE /api/internships/{id}`, `POST /api/internships/{id}/close`, `POST /api/internships/{id}/reopen`, `GET /api/internships/{id}/applicants`, `PUT /api/applications/{id}/status` |
| Student and company | `PUT /api/account/password`, `POST /api/account/delete` |
| Admin | `GET /api/admin/dashboard`, `/api/admin/companies` (list, counts, export, status, delete), `/api/admin/internships` (list, export, status), `/api/admin/students` (list, export), `/api/admin/applications` (list, export) |

Errors use Problem Details. Typical codes: `400` validation, `401` not logged in, `403` wrong role, `404` not found, `409` conflict (duplicate, capacity reached, already decided), `429` too many requests.

## Getting started

**Prerequisites:** the .NET 10 SDK and a SQL Server instance (the default connection string uses `localhost` with Windows authentication).

1. **Clone and open** the solution.

2. **Check the connection string** in `Tadreebcom/appsettings.json` (`ConnectionStrings:DefaultConnection`).

3. **Set the secrets** (they are intentionally not in the repository):

   ```powershell
   dotnet user-secrets init --project Tadreebcom
   dotnet user-secrets set "Jwt:Key" "a-long-random-string-of-at-least-32-characters" --project Tadreebcom
   dotnet user-secrets set "Admin:PasswordHash" '<bcrypt hash of the admin password>' --project Tadreebcom
   ```

   The admin is a configuration identity, not a database row. Generate its hash in enhanced BCrypt mode, for example with a throwaway file-based app:

   ```csharp
   #:package BCrypt.Net-Next@4.0.3

   Console.WriteLine(BCrypt.Net.BCrypt.EnhancedHashPassword("YourAdminPassword", 12));
   ```

   Run it with `dotnet run hash.cs`. Use single quotes around the hash in PowerShell, because it contains `$`.

4. **Run the API.** With `Seeding:DemoData` set to `true`, the database is created, migrations are applied and demo data is inserted automatically on the first start:

   ```powershell
   dotnet run --project Tadreebcom
   ```

   Without seeding, apply the migrations yourself:

   ```powershell
   dotnet ef database update --project Infrastructure --startup-project Tadreebcom
   ```

5. **Open** the URL printed in the console, then `/scalar` for the API explorer and `/health` for the health check.

To reset the demo data, drop the database and start the app again:

```powershell
dotnet ef database drop --project Infrastructure --startup-project Tadreebcom --force
```

### Demo accounts

The demo data only loads in the Development environment and only into an empty database. Every demo account uses the password `Password1`.

| Role | Email | Notes |
|---|---|---|
| Admin | `admin@gmail.com` | Password is the one you hashed in step 3 |
| Student | `student1@gmail.com` to `student10@gmail.com` | `student7` has exactly 5 pending applications |
| Company | `company1@gmail.com` to `company6@gmail.com` | Approved |
| Company | `company7@gmail.com`, `company8@gmail.com` | Pending, login returns 403 until approved |
| Company | `company9@gmail.com` | Rejected |

To call protected endpoints in Scalar, log in with `POST /api/auth/login`, copy the token, and paste it into the **Authorize** box.

### Configuration

| Key | Purpose |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection |
| `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiryMinutes` | Token settings (the key is a secret) |
| `Admin:Email` | Admin login email (the hash is a secret) |
| `Cors:AllowedOrigins` | Front-end origins allowed to call the API |
| `RateLimiting:*` | The three rate-limit tiers |
| `Seeding:DemoData` | Insert demo data in Development (set to `false` before deploying) |
