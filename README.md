# TravelConnectBD

A full-stack travel community and tour discovery platform for Bangladesh built with **.NET 10** using a clean N-tier architecture (`DAL` → `BLL` → `API` / `Web`).

## Features

- **Role-Based Access Control**
  - **Tourist** — Explore destinations, join travel groups and tours, post updates, like, and comment.
  - **Tour Guide** — Manage guided tours, track participants, and showcase professional profiles (with verification status).
  - **Manager** — Oversee platform users and send notifications.
  - **Admin** — Full system control including user/role management, destination catalog, reports, audit logs, and platform stats.
- **Destination Discovery** — Browse and search destinations across Bangladesh (Cox's Bazar, Sajek Valley, Saint Martin's Island, Sundarbans, Bandarban, Sreemangal) with local travel photos.
- **Travel Groups & Guided Tours** — Create and join public/private travel groups and guided tour packages.
- **Social Feed** — Share posts with images, like, and comment with the travel community.
- **Notifications System** — In-app notifications with unread count, mark as read, mark all as read, and delete support.
- **Security & Auditing** — JWT authentication for the API, cookie authentication for the web frontend, FluentValidation, soft deletes, and audit logging.

## Project Structure

```text
TravelConnectBD/
├── TravelConnectBD.DAL/   # Entities, Enums, DbContext, Repositories, UnitOfWork, Migrations
├── TravelConnectBD.BLL/   # DTOs, Interfaces, Services, Validators, AutoMapper, DI
├── TravelConnectBD.API/   # REST API (JWT Auth, Swagger, File Uploads)
└── TravelConnectBD.Web/   # ASP.NET Core Razor Pages frontend
```

## Tech Stack

- **.NET 10** / **ASP.NET Core** (Web API & Razor Pages)
- **Entity Framework Core** (SQL Server)
- **JWT Bearer Authentication** & **Cookie Authentication**
- **AutoMapper** & **FluentValidation**
- **Bootstrap 5**

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or remote)
- EF Core CLI (`dotnet tool install --global dotnet-ef`)

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/LtGhost-SAS/TravelConnectBD.git
   cd TravelConnectBD
   ```

2. **Add your local secrets**
   Passwords and keys are not stored in git. Copy the example file and fill it in:
   ```bash
   cp TravelConnectBD.API/appsettings.Local.example.json TravelConnectBD.API/appsettings.Local.json
   ```
   - `ConnectionStrings:DefaultConnection`: your SQL Server password
   - `Jwt:Key`: any random string of at least 32 characters
   - `SeedAdmin`: the first Admin account. It is created on the first start if no admin exists, then ignored.

   `appsettings.Local.json` is in `.gitignore`, so it stays on your computer.

3. **Apply database migrations**
   ```bash
   dotnet ef database update --project TravelConnectBD.DAL --startup-project TravelConnectBD.API
   ```

4. **Run the API**
   ```bash
   dotnet run --project TravelConnectBD.API
   ```

5. **Run the Web frontend**
   ```bash
   dotnet run --project TravelConnectBD.Web
   ```

## Key API Endpoints

| Area | Endpoint | Description |
|------|----------|-------------|
| Auth | `POST /api/auth/register` | Register a Tourist or TourGuide account |
| Auth | `POST /api/auth/login` | Authenticate and receive a JWT token |
| Destinations | `GET /api/destinations` | Search and list destinations |
| Tours | `GET /api/tours` | Browse guided tours |
| Groups | `GET /api/groups` | Browse travel groups |
| Posts | `GET /api/posts` | Community social feed |
| Notifications | `GET /api/notifications` | List current user's notifications |
| Notifications | `GET /api/notifications/unread-count` | Get unread notification count |
| Notifications | `POST /api/notifications` | Send a notification (`Admin`, `Manager`) |
| Notifications | `POST /api/notifications/{id}/read` | Mark a notification as read |
| Notifications | `POST /api/notifications/read-all` | Mark all notifications as read |
| Admin | `GET /api/admin/stats` | Platform statistics (`Admin`) |

## License

This project is intended for educational and development purposes.
