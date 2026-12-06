# School Portal — Web App 2 (Entity Framework Code First)

A full-stack Student/Teacher portal aligned to the supplied **Windows Web App – Entity Framework Code First Full-Stack Implementation** assignment.

## Technology
- Visual Studio Community 2022, ASP.NET Core Web API (.NET 8)
- Entity Framework Core Code First + SQL Server
- React + Axios
- JWT authentication; BCrypt password hashing
- Backend: xUnit + Moq
- Frontend: Jest + React Testing Library
- Browser automation: Selenium WebDriver with C# + xUnit
- IIS Express / local IIS deployment

## Included features
- Student and Teacher registration using Name, Date of Birth, Designation, Email and Password
- Login with JWT token generation and role claims
- Passwords stored as BCrypt hashes, never as plain text
- Student users can read records only; Teacher users can create, read, update and delete records
- Backend authorization is enforced by `[Authorize(Roles="Teacher")]`, not merely by hiding UI controls
- EF Core entities, DbContext, Fluent API constraints, navigation property and relationship
- Seed student records through `HasData` so they are inserted by the initial migration
- SQL Server connection configuration and migration workflow
- React role-aware dashboard and API client that attaches JWT in the Authorization header
- Unit, component/API-state and browser E2E test projects

## Prerequisites
- Visual Studio 2022 Community with ASP.NET and web development workload
- .NET 8 SDK
- SQL Server LocalDB, Express or Developer edition; SSMS recommended
- Node.js 20 or later and npm
- Google Chrome (Selenium Manager locates the matching driver automatically)

## 1. Open the solution
Open `backend/SchoolPortal.sln` in Visual Studio. Restore NuGet packages.

## 2. Configure SQL Server and JWT
The default connection string targets `(localdb)\\MSSQLLocalDB`. If using another instance, configure User Secrets from `backend/SchoolPortal.Api`:

```powershell
cd backend/SchoolPortal.Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SQL_SERVER;Database=SchoolPortalCodeFirstDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
dotnet user-secrets set "Jwt:Key" "REPLACE_WITH_A_RANDOM_SECRET_AT_LEAST_32_CHARACTERS_LONG"
```

A development-only signing key exists in `appsettings.Development.json` so the project can be run locally without setup. Replace it with your own User Secret before sharing or deploying. Never commit production secrets.

## 3. Create the database using Code First migrations
Run these commands from `backend/SchoolPortal.Api`:

```powershell
dotnet tool install --global dotnet-ef --version 8.*   # once per machine
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
```

The initial migration is generated on the target machine to ensure it matches the installed EF Core tooling. The `HasData` records in `SchoolPortalDbContext` are included in that migration. To demonstrate the other migration commands:

```powershell
dotnet ef migrations add AddStudentContactField
dotnet ef database update
dotnet ef migrations remove   # only removes the last migration if it has not been applied
```

If the last migration has already been applied, first migrate the database back to the previous migration before removing it. Do not run `EnsureCreated()`; this project uses the migrations workflow.

## 4. Run the API
In Visual Studio, set `SchoolPortal.Api` as the startup project and choose **IIS Express**. The IIS Express HTTPS URL is `https://localhost:44387`; Swagger opens at `/swagger`.

Alternatively, from the API folder:

```powershell
dotnet run
```

The project profile uses `https://localhost:7080` and `http://localhost:5080`.

## 5. Run the React frontend
Open a second terminal:

```powershell
cd frontend
Copy-Item .env.example .env.local
npm install
npm run dev
```

Open `http://localhost:5173`. If you run the API under IIS Express rather than the project profile, edit `frontend/.env.local` to:

```env
VITE_API_URL=https://localhost:44387/api
```

For local HTTPS development, trust the ASP.NET Core development certificate if the browser blocks the API request:

```powershell
dotnet dev-certs https --trust
```

## 6. Demo workflow
1. Register a Teacher account and sign in.
2. Create, edit and delete student records from the Teacher dashboard.
3. Register a Student account and sign in.
4. Confirm the Student can view records but does not see CRUD controls.
5. Verify that a Student token cannot call POST, PUT or DELETE `/api/Records` even if the request is sent directly. The API returns 403 Forbidden.

Teacher self-registration is enabled for assignment demonstration. In a production application, teacher accounts should be provisioned or approved by an administrator.

## 7. Run tests
### Backend xUnit + Moq
From the repository root:

```powershell
cd backend
dotnet test SchoolPortal.sln
```

The `StudentRecordServiceTests` mock the repository with Moq and cover mapping, create, update, missing-record and delete behavior. `AuthServiceTests` use EF Core InMemory for registration, duplicate email, password hashing and age validation.

### Frontend Jest + React Testing Library

```powershell
cd frontend
npm install
npm test
```

Tests cover form submission, role-specific UI, successful API data loading, API error handling and create requests.

### Selenium WebDriver + C# + xUnit
Start SQL Server, apply migrations, run the API and start the React frontend first. Then run:

```powershell
cd e2e/SchoolPortal.E2E
dotnet test
```

Optional environment variable: `E2E_BASE_URL` (defaults to `http://localhost:5173`). The four browser tests cover registration/login, Teacher create-update-delete workflow, Student read-only enforcement and logout. Selenium Manager resolves the Chrome driver automatically; Chrome must be installed.

Use a dedicated local test database. The browser tests create unique test users and a temporary record; they delete the record during the CRUD scenario.

## 8. IIS deployment notes
- In Visual Studio, choose the IIS Express profile for local IIS Express execution.
- For local IIS, publish the API from Visual Studio, install the .NET 8 Hosting Bundle on the IIS machine, create an application pool with **No Managed Code**, configure the site binding, and set production connection string/JWT key through environment variables or secure configuration.
- Build the React frontend with `npm run build`; deploy the generated `frontend/dist` files to the static site root or configure IIS static-file hosting.
- Update the API CORS origin to the deployed frontend origin and set the frontend `VITE_API_URL` to the deployed API endpoint before building.
- Use HTTPS and a strong secret in any shared environment.

## Project layout

```text
WebApp2_EFCodeFirst/
  backend/
    SchoolPortal.sln
    SchoolPortal.Api/       # API, entities, DbContext, repository, services, controllers
    SchoolPortal.Tests/     # xUnit + Moq tests
  frontend/                 # React + Axios + Jest/RTL
  e2e/SchoolPortal.E2E/      # Selenium WebDriver + C# + xUnit
  docs/                     # assignment coverage checklist
```

## Verification note
The source files and ZIP structure are packaged here. The build and test suites must be run on your Windows machine with .NET 8, SQL Server, Node.js and Chrome installed; this packaging environment does not have the .NET SDK. Do not interpret included test files as proof that they have already passed locally.
