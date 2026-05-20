# 🖨️ 3D PrintTracker

A web portal for managing 3D print orders. Administrators publish print jobs; Users with 3D printers claim items, report progress, and log shipment tracking IDs.

## Features

- **Order management** — create, edit, hide/restore orders with screenshots, model file links, descriptions, and ETAs
- **Commitments** — users commit to printing a number of items and track their progress (printed → sent)
- **Role-based access** — Admin and User roles with JWT authentication
- **User management** — admins create and manage accounts; users update their own nickname and password

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | Angular 20 (standalone components, signals) |
| Backend | .NET 10 Web API (C#) |
| Database | PostgreSQL 16 |
| ORM | Entity Framework Core + Npgsql |
| Auth | JWT (BCrypt password hashing) |
| Deployment | Docker / Docker Compose |

---

## Running with Docker (recommended)

**Prerequisites:** [Docker Desktop](https://www.docker.com/products/docker-desktop/)

```bash
docker compose up --build
```

The app will be available at **http://localhost:8080**.

The database is created and migrated automatically on first start.

**Default admin account:**
- Email: `admin@printtracker.local`
- Password: `Admin123!`

> **Security:** Before deploying to a public environment, change the `Jwt__Key` in `docker-compose.yml` and the default admin password.

---

## Running Locally (development)

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22+](https://nodejs.org/)
- [PostgreSQL 16](https://www.postgresql.org/download/) running on `localhost:5432`

### 1. Database

Create a database named `printtracker` (or adjust the connection string below).

### 2. Backend

```bash
cd server/PrintTracker.Api
dotnet run
```

The API starts on `http://localhost:5249`. Migrations run automatically on startup.

To override the connection string or JWT settings, edit `appsettings.json` or set environment variables:

```bash
$env:ConnectionStrings__Default = "Host=localhost;Port=5432;Database=printtracker;Username=postgres;Password=postgres"
$env:Jwt__Key = "YourSecretKeyAtLeast32Characters!!"
```

### 3. Frontend

```bash
cd client
npm install
npx ng serve
```

The Angular dev server starts on **http://localhost:4200** and proxies API calls to the backend.

---

## Project Structure

```
client/                     Angular 20 SPA
  src/app/
    components/             login, layout, order-list, order-detail,
                            order-form, my-commitments, user-management, profile
    services/               AuthService, OrderService, CommitmentService, UserService
    models/                 TypeScript interfaces

server/PrintTracker.Api/    .NET 10 Web API
  Controllers/              Auth, Orders, Commitments, Users
  Models/                   User, Order, Commitment
  DTOs/                     Request/response data transfer objects
  Data/                     EF Core DbContext + seed data
  Services/                 JWT token generation
  Migrations/               EF Core migrations

db/init.sql                 Reference SQL schema
Dockerfile                  Multi-stage build (Angular + .NET in one image)
docker-compose.yml          App + PostgreSQL
REQUIREMENTS.md             Full feature and API specification
```

---

## Environment Variables

| Variable | Default | Description |
|---|---|---|
| `ConnectionStrings__Default` | `Host=localhost;...` | PostgreSQL connection string |
| `Jwt__Key` | *(must be set)* | Secret key for signing JWTs (min 32 chars) |
| `Jwt__Issuer` | `PrintTracker` | JWT issuer claim |
| `Jwt__Audience` | `PrintTrackerApp` | JWT audience claim |
| `ASPNETCORE_URLS` | `http://+:8080` | Kestrel listen address (set in Docker) |
