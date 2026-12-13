# JobPortal

An ASP.NET Core job portal with vacancy listings, multi-step application forms, and admin management.

## Description

JobPortal lets visitors browse job vacancies and submit multi-step job
applications (personal details, education, languages, etc.), while
authenticated administrators manage vacancies, applications, and lookup
data (countries, degrees, languages, genders) through an admin area.

## Tech Stack

- ASP.NET Core (MVC), targeting .NET 9
- Entity Framework Core (SQL Server)
- ASP.NET Core Identity (authentication/authorization, Areas/Identity)
- Razor views, Bootstrap
- Azure Pipelines for CI (`azure-pipelines.yml`)

## Features

- **Vacancy listings** — browse and view open job vacancies
  (`VacanciesController`).
- **Multi-step application form** — apply to a job through a guided,
  multi-step form capturing personal info, education, languages, and other
  lookup-driven fields (`JobsController`, `Models/Application*.cs`,
  lookup models such as `Country`, `Degree`, `Language`, `Gender`).
- **Admin management** — an authenticated admin area (ASP.NET Core
  Identity) for managing vacancies and reviewing applications.
- **Email notifications** — outgoing mail support configured via
  `MailSettings` (e.g. notifying applicants/admins).

## Architecture

Classic ASP.NET Core MVC layering:

- `Controllers/` — `HomeController`, `JobsController`, `VacanciesController`
  handle public-facing routes.
- `Areas/Identity/` — ASP.NET Core Identity scaffolding for
  authentication and account management.
- `Models/` — EF Core entities and view models (`Job`, `Application`,
  lookup tables, and view models used by the multi-step form).
- `Migrations/` — EF Core migrations for the SQL Server schema.
- `Data/SeedData.cs` — seeds roles and an initial admin user on startup.
- `Views/` — Razor views rendered by the controllers above.

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server (local or remote)

### Installation

```bash
git clone <repo-url>
cd JobPortal
dotnet restore
```

Update the `DefaultConnection` string in `appsettings.json` to point at your
own SQL Server instance, then apply migrations:

```bash
dotnet ef database update
```

Run the application:

```bash
dotnet run
```

## Configuration

`appsettings.json` contains:

- `ConnectionStrings:DefaultConnection` — SQL Server connection string;
  update it for your own environment.
- `MailSettings` — outgoing mail configuration (host/port/display name/
  mail address). The `Password` value is a **placeholder**
  (`<MAIL_PASSWORD>`) — supply your own SMTP credential (e.g. via user
  secrets or environment configuration) rather than committing a real one.

`Data/SeedData.cs` seeds a default admin account on first run. Its seed
password is also a **placeholder** (`<SEED_USER_PASSWORD>`) — replace it
with a value that satisfies ASP.NET Core Identity's password policy before
running the seed in your own environment.

### Continuous Integration

`azure-pipelines.yml` defines an Azure Pipelines build that restores NuGet
packages, builds the solution, and runs tests on `windows-latest`.

## Project Context

This is a portfolio project demonstrating an ASP.NET Core MVC application
with EF Core, ASP.NET Core Identity, a multi-step public-facing form, and a
basic admin workflow.

## Author

Sayed Abdul Azeem Zahed
