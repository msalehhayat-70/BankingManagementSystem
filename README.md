# Banking Management System

A full-featured banking application built with C# (.NET 8), SQLite, Entity Framework Core, and Docker. The system supports two roles — Administrator and Account Holder — with complete account management and transaction capabilities.

---

## Why This Project Was Created

This project was developed as an academic assignment to demonstrate practical proficiency in the following areas.

**Software Engineering Concepts**
- Object-Oriented Programming — classes, encapsulation, separation of concerns
- Clean Architecture — business logic fully separated from UI code
- Database design — relational schema with foreign keys, cascade operations, and indexing

**Technologies**
- Desktop application development using Windows Forms and .NET 8
- Database integration using SQLite and Entity Framework Core
- REST API development using ASP.NET Core
- Containerization using Docker and Docker Compose

**Real-World Practices**
- Input validation and error handling throughout the application
- Secure credential verification for both admin and user roles
- Confirmation dialogs before all destructive or financial operations
- Persistent data storage that survives application restarts

The objective was to build a realistic banking system where an administrator manages accounts and users perform daily banking operations, all backed by a proper database with full transaction history.

---

## Project Overview

The system is structured as a two-tier application.

| Tier | Technology | Description |
|------|-----------|-------------|
| Desktop Frontend | Windows Forms, .NET 8 | GUI application for Admin and User dashboards |
| Backend API | ASP.NET Core Web API | REST API containerized in Docker |
| Database | SQLite, EF Core 8 | File-based database with automatic schema creation |

The desktop application runs standalone on Windows without requiring Docker. The Docker container provides the same banking logic as a REST API, allowing the system to be deployed on a server or shared with others who do not have .NET installed.

---

## Features

### Administrator Panel

| Feature | Description |
|---------|-------------|
| Secure Login | Username and password authentication |
| Create Account | Create user accounts with name, 4-digit PIN, and optional initial deposit |
| View All Accounts | Table of all accounts with current balances |
| Search Account | Locate any account by account number |
| Delete Account | Remove accounts with confirmation; all transactions removed automatically |
| Total Balance | View total assets under management with per-account average |
| All Transactions | Complete transaction log across all accounts, sorted by date |
| Edit Profile | Update admin username and change password with current-password verification |
| Register New Admin | Create additional administrator accounts with duplicate-username validation |

### User Panel

| Feature | Description |
|---------|-------------|
| Secure Login | Account number and 4-digit PIN authentication |
| Check Balance | Live balance display with account details |
| Deposit | Add funds with amount validation and confirmation dialog |
| Withdraw | Remove funds with balance check and confirmation dialog |
| Transfer | Send money to another account with recipient name preview before confirmation |
| Transaction History | Full history for the current account, sorted by most recent |
| Edit Profile | Update display name and change PIN with current-PIN verification |

### Application Features

- Animated splash screen on startup with progress bar and fade transitions
- Toast notification system with slide-in animations for success, error, warning, and info states
- Confirmation dialogs before every financial operation and every destructive action
- Sidebar navigation with active-state highlighting
- Dynamic view loading — content panels swap in and out without recreating the form
- Database created automatically on first run with default admin account seeded

---

## Technology Stack

| Technology | Version | Purpose |
|-----------|---------|---------|
| C# | 12.0 | Primary language |
| .NET | 8.0 | Application runtime |
| Windows Forms | .NET 8 | Desktop GUI framework |
| SQLite | Latest | Embedded relational database |
| Entity Framework Core | 8.0.0 | Object-relational mapper |
| ASP.NET Core | .NET 8 | Web API framework for Docker backend |
| Swashbuckle / Swagger | 6.5.0 | Interactive API documentation |
| Docker | Latest | Container runtime |
| Docker Compose | 3.9 | Container orchestration |
| Visual Studio | 2022 | Integrated development environment |

---

## System Architecture

```
Windows Machine
|
|-- WinForms GUI Application (.exe)
|   |-- SplashForm          (animated startup screen)
|   |-- LoginForm           (role selection and authentication)
|   |-- AdminDashboardForm  (administrator control panel)
|   +-- UserDashboardForm   (account holder panel)
|
|-- Business Logic Layer
|   +-- BankService.cs      (all banking operations, no UI dependencies)
|
|-- Data Layer
|   |-- BankingDbContext.cs  (EF Core configuration and schema)
|   +-- banking.db           (SQLite database file, auto-created on first run)
|
+-- Docker Desktop (optional, for API deployment)
    |
    |-- banking-backend container (port 5000)
    |   |-- ASP.NET Core Web API
    |   |-- BankingService.cs
    |   +-- BankingDbContext.cs
    |
    +-- banking_data volume
        +-- /app/data/banking.db  (persists across container restarts)
```

---

## Project Structure

```
BankingManagementSystem/
|
|-- BankingManagementSystem.sln       (open this in Visual Studio 2022)
|-- BankingManagementSystem.csproj    (WinForms project file)
|-- Program.cs                         (entry point: DB init, splash, login)
|-- .dockerignore                      (excludes Windows build artifacts from Docker)
|
|-- Models/
|   |-- User.cs                        (account holder entity)
|   |-- Admin.cs                       (administrator entity)
|   +-- Transaction.cs                 (transaction entity and TransactionType enum)
|
|-- Data/
|   +-- BankingDbContext.cs            (EF Core DbContext, schema, seed data)
|
|-- Services/
|   +-- BankService.cs                 (all business logic: auth, CRUD, transactions)
|
|-- Forms/
|   |-- SplashForm.cs                  (5-second animated landing screen)
|   |-- LoginForm.cs                   (login with admin registration link)
|   |-- AdminSignupForm.cs             (new administrator registration)
|   |-- AdminDashboardForm.cs          (full admin control panel)
|   |-- UserDashboardForm.cs           (user banking panel)
|   +-- Toast.cs                       (toast notification system)
|
|-- BankingApi/                        (Docker backend project)
|   |-- BankingApi.csproj              (ASP.NET Core project file)
|   |-- Program.cs                     (API startup and Swagger configuration)
|   |-- appsettings.json
|   |-- Controllers/
|   |   |-- AuthController.cs          (POST /api/auth/admin and /api/auth/user)
|   |   |-- AccountsController.cs      (GET, POST, DELETE /api/accounts)
|   |   |-- TransactionsController.cs  (deposit, withdraw, transfer, history)
|   |   |-- AdminController.cs         (admin registration and profile management)
|   |   +-- HealthController.cs        (GET /api/health)
|   |-- Models/
|   |   +-- ApiModels.cs               (entities, DTOs, request and response records)
|   |-- Services/
|   |   +-- BankingService.cs          (mirrors WinForms BankService exactly)
|   +-- Data/
|       +-- BankingDbContext.cs        (same schema, DB path from environment variable)
|
+-- Docker/
    |-- Dockerfile                     (multi-stage .NET 8 build)
    +-- docker-compose.yml             (service, port, and volume configuration)
```

---

## Getting Started

### Prerequisites

**To run the desktop application:**

- Windows 10 or Windows 11
- Visual Studio 2022 (Community edition is free — https://visualstudio.microsoft.com/downloads/)
  - During installation, select the **.NET desktop development** workload
- .NET 8 SDK is included with Visual Studio 2022 automatically

**To run the Docker container:**

- Docker Desktop for Windows — https://www.docker.com/products/docker-desktop/
- After installation, open Docker Desktop and wait for the engine to start before running commands

---

### Option A — Run the Desktop Application (Visual Studio)

**Step 1.** Clone the repository.

```bash
git clone https://github.com/YOUR_USERNAME/BankingManagementSystem.git
```

**Step 2.** Open the solution file in Visual Studio 2022.

```
Double-click BankingManagementSystem.sln
```

**Step 3.** Restore NuGet packages.

Visual Studio restores packages automatically when the solution loads. If it does not, right-click the solution in Solution Explorer and choose Restore NuGet Packages.

**Step 4.** Set the startup project.

Right-click **BankingManagementSystem** in Solution Explorer and select Set as Startup Project.

**Step 5.** Run the application.

Press **F5** or click the Play button in the toolbar.

On the first run, the application will automatically:

1. Create `banking.db` in `bin\Debug\net8.0-windows\`
2. Seed the default administrator account
3. Show the animated splash screen for 5 seconds
4. Open the login form

---

### Option B — Run with Docker

This option runs the banking backend as a REST API inside a container. No .NET installation is required — only Docker Desktop.

**Step 1.** Confirm that Docker Desktop is open and the engine is running. The status bar at the bottom of Docker Desktop will show "Engine running."

**Step 2.** Open PowerShell and navigate to the project folder.

```powershell
cd "C:\path\to\BankingManagementSystem"
```

**Step 3.** Build and start the container.

```powershell
docker-compose -f "Docker\docker-compose.yml" up -d --build
```

On the first run, Docker downloads the .NET 8 base images (approximately 500 MB total). This is a one-time download. All subsequent runs use the local cache and start within seconds.

**Step 4.** Confirm the container is running.

```powershell
docker ps
```

The output should include `banking-backend` with status `Up` and port mapping `0.0.0.0:5000->5000/tcp`.

**Step 5.** Open the following URLs in a browser to confirm the API is working.

```
http://localhost:5000/api/health
http://localhost:5000/swagger
```

**Step 6.** Stop the container.

```powershell
docker-compose -f "Docker\docker-compose.yml" down
```

#### Additional Docker commands

```powershell
# Start a previously built container
docker start banking-backend

# Stop the running container
docker stop banking-backend

# View container logs
docker logs banking-backend

# Stream logs in real time
docker logs -f banking-backend

# List all containers including stopped ones
docker ps -a

# Back up the database file from the container
docker cp banking-backend:/app/data/banking.db ./banking_backup.db

# Remove the container (data volume is preserved)
docker rm banking-backend
```

#### Sharing the Docker image

**Method 1 — Docker Hub**

```powershell
docker tag docker-banking-api YOUR_DOCKERHUB_USERNAME/banking-api:latest
docker login
docker push YOUR_DOCKERHUB_USERNAME/banking-api:latest
```

Anyone with Docker can then run it with:

```powershell
docker run -d -p 5000:5000 -v banking_data:/app/data --name banking-backend YOUR_DOCKERHUB_USERNAME/banking-api:latest
```

**Method 2 — Export as a file**

```powershell
# Save the image
docker save -o banking-api.tar docker-banking-api:latest

# Recipient loads and runs it
docker load -i banking-api.tar
docker run -d -p 5000:5000 -v banking_data:/app/data --name banking-backend docker-banking-api:latest
```

---

## Default Credentials

| Role | Field | Value |
|------|-------|-------|
| Administrator | Username | admin |
| Administrator | Password | admin123 |
| Account Holder | Account Number | Generated when admin creates the account |
| Account Holder | PIN | Set by the administrator during account creation |

Change the default admin password after first login using the Edit Profile section in the Admin Dashboard.

---

## REST API Reference

Base URL: `http://localhost:5000`

Full interactive documentation with example request and response bodies is available at `http://localhost:5000/swagger` when the container is running.

### Health

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/health | Returns application status and version |

### Authentication

| Method | Endpoint | Request Body |
|--------|----------|-------------|
| POST | /api/auth/admin | `{"username": "admin", "password": "admin123"}` |
| POST | /api/auth/user | `{"accountNumber": "1234567890", "pin": "1234"}` |

### Accounts

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/accounts | All accounts ordered by name |
| GET | /api/accounts/{number} | Single account by account number |
| POST | /api/accounts | Create a new account |
| DELETE | /api/accounts/{number} | Delete account and all transactions |
| GET | /api/accounts/balance/total | Total balance across all accounts |

### Transactions

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/transactions | All transactions (administrator view) |
| GET | /api/transactions/{accountNumber} | History for one account |
| POST | /api/transactions/deposit | Deposit money |
| POST | /api/transactions/withdraw | Withdraw money |
| POST | /api/transactions/transfer | Transfer between accounts |

### Admin Management

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /api/admin/register | Register a new administrator |
| PUT | /api/admin/username | Update an administrator's username |
| PUT | /api/admin/password | Change an administrator's password |
| PUT | /api/admin/user/name | Update a user's display name |
| PUT | /api/admin/user/pin | Change a user's PIN |

---

## Database Schema

```
Admins
    Id          INTEGER    Primary key, auto-increment
    Username    TEXT       Unique index, not null
    Password    TEXT       Not null
    FullName    TEXT       Default empty string

Users
    Id              INTEGER    Primary key, auto-increment
    AccountNumber   TEXT       Unique index, not null, 10-digit generated value
    Name            TEXT       Not null
    Balance         TEXT       Stored as TEXT for exact decimal round-trip
    PIN             TEXT       4-digit string
    CreatedAt       TEXT       ISO 8601 datetime

Transactions
    Id                    INTEGER    Primary key, auto-increment
    AccountNumber         TEXT       Not null
    UserId                INTEGER    Foreign key references Users(Id), cascade delete
    Type                  INTEGER    0 = Deposit, 1 = Withdrawal, 2 = Transfer
    Amount                TEXT       Stored as TEXT for exact decimal round-trip
    TargetAccountNumber   TEXT       Populated for Transfer type only
    Date                  TEXT       ISO 8601 datetime
    Description           TEXT       Human-readable operation description
```

**Relationships**

- One User has many Transactions (one-to-many relationship)
- Deleting a User automatically deletes all associated Transactions (cascade delete)
- AccountNumber on Users has a unique index for fast account lookup
- Username on Admins has a unique index to prevent duplicate registrations

---

## Docker Architecture Explained

Windows Forms GUI applications cannot run inside Docker containers for the following technical reasons.

- Docker containers run Linux-based operating systems
- Linux containers have no graphical display server
- Windows Forms requires the Windows Desktop runtime and an active display

The solution implemented in this project follows the industry-standard pattern for applications that include a desktop GUI component.

```
Windows Machine                           Docker Container
                                          
WinForms Application (.exe)    HTTP       banking-backend
    Admin Dashboard       ----------->    ASP.NET Core Web API
    User Dashboard           port 5000    BankService (all logic)
    Login Screen                          banking.db (volume)
    
Runs natively on Windows only.            Runs on any machine with Docker.
No Docker required.                       No .NET or Visual Studio required.
```

This same pattern is used in widely deployed commercial software including Microsoft Teams, Visual Studio Code, and many enterprise banking and financial platforms where a native desktop client communicates with a containerized backend service.

---

## Development Process

The project was built across six phases.

**Phase 1 — Data Models and Database**
Designed entity classes for User, Admin, and Transaction. Configured Entity Framework Core with SQLite and defined the schema including relationships, unique indexes, and seed data for the default admin account.

**Phase 2 — Business Logic Layer**
Built `BankService.cs` containing all operations: authentication, account CRUD, deposits, withdrawals, transfers, profile management, and admin registration. This layer has no dependency on any UI framework.

**Phase 3 — Windows Forms UI**
Constructed the splash screen, login form, admin dashboard, and user dashboard using a container-swap architecture where views load dynamically inside a persistent shell form without recreating the entire window.

**Phase 4 — UI Polish and Validation**
Added the toast notification system, confirmation dialogs for all financial and destructive operations, active sidebar navigation highlighting, and real-time balance updates following each transaction.

**Phase 5 — Docker Backend**
Created the ASP.NET Core Web API project that mirrors the WinForms BankService. Wrote the multi-stage Dockerfile for efficient builds, the docker-compose configuration with a named persistent volume, and the health check endpoint for Docker's built-in health monitoring.

**Phase 6 — Bug Fixes and Hardening**
Resolved a SQLite LINQ decimal aggregate translation error. Fixed a timer disposal bug that caused dashboards to close two seconds after opening. Corrected a NuGet fallback path error in Docker caused by Windows-generated `project.assets.json` files containing local Windows paths being copied into the Linux container build context.

---

## NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.EntityFrameworkCore | 8.0.0 | ORM core package |
| Microsoft.EntityFrameworkCore.Sqlite | 8.0.0 | SQLite database provider |
| Microsoft.EntityFrameworkCore.Tools | 8.0.0 | Design-time tooling |
| Swashbuckle.AspNetCore | 6.5.0 | Swagger UI for API documentation |

---

## Troubleshooting

| Problem | Cause | Solution |
|---------|-------|----------|
| Build error: type or namespace not found | NuGet packages not restored | Right-click the solution and select Restore NuGet Packages |
| Login fails with correct credentials | Outdated or corrupted database file | Delete `banking.db` from `bin\Debug\net8.0-windows\` and restart |
| Application window does not appear | Database schema mismatch from older version | Delete `banking.db` and restart; EF Core recreates the schema |
| Docker: cannot connect to the Docker daemon | Docker Desktop is not running | Open Docker Desktop and wait for Engine Running status |
| Docker: port 5000 is already in use | Another process occupies port 5000 | Edit docker-compose.yml and change `5000:5000` to `5001:5000` |
| Docker build fails with NuGet path error | Windows `obj/` folder copied into Linux container | Delete `BankingApi/obj/` and `BankingApi/bin/` folders then rebuild |
| Container stops immediately after starting | Startup exception in the API | Run `docker logs banking-backend` to see the full error message |
| Container stops immediately after starting | Startup exception in the API | Run `docker logs banking-backend` to see the full error message |
| Data lost after container restart | Volume was deleted or not created | Run `docker volume ls` to confirm `banking_data` exists |
