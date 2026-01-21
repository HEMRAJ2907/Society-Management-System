# Society Management System

A modern, full-stack **Residential Society Management Application** built with .NET 8 microservices backend and Angular 18 frontend.

## 🏗️ Architecture

```
Society Management App/
├── backend/                    # .NET 8 Microservices
│   ├── src/
│   │   ├── SocietyMgmt.Shared/         # Shared library (Entities, DTOs, Interfaces)
│   │   ├── SocietyMgmt.AuthService/    # Authentication microservice (Port 5001)
│   │   ├── SocietyMgmt.SocietyService/ # Society management (Port 5002)
│   │   ├── SocietyMgmt.EntryExitService/ # Entry/Exit tracking (Port 5003)
│   │   └── SocietyMgmt.ApiGateway/     # API Gateway with YARP (Port 5000)
│   └── SocietyMgmt.sln
├── frontend/
│   └── society-mgmt-web/       # Angular 18 SPA
└── docker-compose.yml          # Docker orchestration
```

## 🚀 Features

### Backend (Microservices)
- **Authentication Service**: JWT-based auth, role management, refresh tokens
- **Society Service**: Society, Building, Unit, Resident CRUD operations
- **Entry/Exit Service**: Check-in/out tracking, logs, reports
- **API Gateway**: Unified entry point with YARP reverse proxy

### Frontend (Angular 18)
- Modern standalone components with signals
- Material Design UI with custom theming
- Role-based access control
- Responsive dashboard with charts
- Dark/Light theme support

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+](https://nodejs.org/)
- [PostgreSQL 15+](https://www.postgresql.org/) (or use Docker)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (optional)

---

## 🔧 Setup Instructions

### Step 1: Clone & Navigate
```bash
cd "d:\HEMRAJ'S FILE\Society Management app"
```

### Step 2: Setup Backend

#### 2.1 Restore NuGet Packages
```powershell
cd backend
dotnet restore SocietyMgmt.sln
```

#### 2.2 Build the Solution
```powershell
dotnet build SocietyMgmt.sln
```

#### 2.3 Update Database Connection Strings
Edit the `appsettings.Development.json` files in each service:
- `src/SocietyMgmt.AuthService/appsettings.Development.json`
- `src/SocietyMgmt.SocietyService/appsettings.Development.json`
- `src/SocietyMgmt.EntryExitService/appsettings.Development.json`

Update the PostgreSQL connection string:
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=your_db;Username=your_user;Password=your_password"
}
```

#### 2.4 Run Database Migrations
```powershell
# For Auth Service
cd src/SocietyMgmt.AuthService
dotnet ef migrations add InitialCreate
dotnet ef database update

# For Society Service
cd ../SocietyMgmt.SocietyService
dotnet ef migrations add InitialCreate
dotnet ef database update

# For EntryExit Service
cd ../SocietyMgmt.EntryExitService
dotnet ef migrations add InitialCreate
dotnet ef database update
```

#### 2.5 Run Backend Services (Option 1 - Individual)
Open 4 separate terminals:

**Terminal 1 - Auth Service:**
```powershell
cd "d:\HEMRAJ'S FILE\Society Management app\backend\src\SocietyMgmt.AuthService"
dotnet run --urls="http://localhost:5001"
```

**Terminal 2 - Society Service:**
```powershell
cd "d:\HEMRAJ'S FILE\Society Management app\backend\src\SocietyMgmt.SocietyService"
dotnet run --urls="http://localhost:5002"
```

**Terminal 3 - EntryExit Service:**
```powershell
cd "d:\HEMRAJ'S FILE\Society Management app\backend\src\SocietyMgmt.EntryExitService"
dotnet run --urls="http://localhost:5003"
```

**Terminal 4 - API Gateway:**
```powershell
cd "d:\HEMRAJ'S FILE\Society Management app\backend\src\SocietyMgmt.ApiGateway"
dotnet run --urls="http://localhost:5000"
```

---

### Step 3: Setup Frontend

#### 3.1 Install Dependencies
```powershell
cd "d:\HEMRAJ'S FILE\Society Management app\frontend\society-mgmt-web"
npm install
```

#### 3.2 Run Development Server
```powershell
npm start
# OR
ng serve --open
```

The app will be available at: **http://localhost:4200**

---

## 🐳 Docker Setup (Alternative)

### Run everything with Docker Compose:
```powershell
cd "d:\HEMRAJ'S FILE\Society Management app"
docker-compose up --build
```

This will start:
- PostgreSQL database
- Auth Service (port 5001)
- Society Service (port 5002)
- EntryExit Service (port 5003)
- API Gateway (port 5000)
- Frontend (port 4200)

---

## 🔐 Default Credentials

After seeding, you can use these test credentials:

| Role | Email | Password |
|------|-------|----------|
| SuperAdmin | admin@society.com | Admin@123 |
| Resident | resident@society.com | Resident@123 |

---

## 📡 API Endpoints

All APIs are accessible through the Gateway at `http://localhost:5000`:

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `POST /api/auth/refresh-token` - Refresh access token

### Societies
- `GET /api/societies` - Get all societies
- `GET /api/societies/{id}` - Get society by ID
- `POST /api/societies` - Create society (Admin)
- `PUT /api/societies/{id}` - Update society (Admin)
- `DELETE /api/societies/{id}` - Delete society (Admin)

### Residents
- `GET /api/residents` - Get all residents
- `GET /api/residents/{id}` - Get resident by ID
- `POST /api/residents` - Create resident
- `PUT /api/residents/{id}` - Update resident

### Entry/Exit
- `POST /api/entry-exit/check-in` - Record check-in
- `POST /api/entry-exit/check-out` - Record check-out
- `GET /api/entry-exit` - Get entry/exit logs
- `GET /api/entry-exit/summary/{societyId}` - Get summary

---

## 📁 Project Structure

### Backend
```
backend/src/
├── SocietyMgmt.Shared/
│   ├── Entities/           # Domain entities
│   ├── DTOs/               # Data transfer objects
│   ├── Interfaces/         # Repository & service interfaces
│   ├── Exceptions/         # Custom exceptions
│   ├── Validators/         # FluentValidation validators
│   └── Mappings/           # Entity-DTO mappers
├── SocietyMgmt.AuthService/
│   ├── Controllers/        # API endpoints
│   ├── Data/               # DbContext
│   ├── Repositories/       # Data access
│   ├── Services/           # Business logic
│   └── Middleware/         # Exception handling
└── ... (similar for other services)
```

### Frontend
```
frontend/society-mgmt-web/src/app/
├── core/
│   ├── components/         # Header, Sidenav
│   ├── guards/             # Auth, Role guards
│   ├── interceptors/       # HTTP interceptors
│   ├── models/             # TypeScript models
│   └── services/           # API services
├── features/
│   ├── auth/               # Login, Register
│   ├── dashboard/          # Main dashboard
│   ├── admin/              # Admin pages
│   ├── resident/           # Resident pages
│   └── entry-exit/         # Entry/Exit pages
└── environments/           # Config files
```

---

## 🛠️ Tech Stack

### Backend
- .NET 8
- Entity Framework Core 8
- PostgreSQL
- JWT Authentication
- FluentValidation
- Serilog
- YARP Reverse Proxy

### Frontend
- Angular 18 (Standalone Components)
- Angular Material
- RxJS
- Chart.js
- SCSS

---

## 📞 Support

For issues or questions, please create an issue in the repository.

---

**Built with ❤️ for modern residential communities**
