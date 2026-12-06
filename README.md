# School Portal — Web App 2 (EF Core Code First)

Full-stack Student/Teacher portal for the **Windows Web App – Entity Framework Code First Full-Stack Implementation** assignment.

| Layer | Technology |
|---|---|
| API | ASP.NET Core 8 Web API, EF Core 8 Code First, SQL Server |
| Database | SQL Server, EF Core migration and seed data |
| Security | JWT bearer authentication, role-based authorization, BCrypt password hashes |
| Frontend | React 18, Vite, Axios, React Router |
| Backend tests | xUnit + Moq / EF Core InMemory |
| Frontend tests | Jest + React Testing Library |
| Browser tests | Selenium WebDriver + C# + xUnit (Chrome) |
| Local hosting | IIS Express in Visual Studio |

## Roles and registration

Registration collects **Name, Date of Birth, Designation (Student or Teacher), Email and Password**.
The Designation dropdown determines the account role:
- **Student:** can read student records.
- **Teacher:** can create, read, update and delete student records.

The API enforces write access with `[Authorize(Roles = "Teacher")]`; hiding controls in React is not the security boundary. Teachers must be at least 18 years old. Passwords are hashed with BCrypt.

## Project structure

- `backend/SchoolPortal.sln` — API and backend test solution.
- `backend/SchoolPortal.Api/` — controllers, DTOs, EF Core models/context, migration, repositories and services.
- `backend/SchoolPortal.Tests/` — xUnit + Moq tests.
- `frontend/` — React application and Jest/RTL tests.
- `e2e/SchoolPortal.E2E/` — Selenium browser tests.
- `docs/ASSIGNMENT-COVERAGE.md` — assignment requirement mapping.

## Prerequisites

Visual Studio 2022 Community with the ASP.NET/web workload, .NET 8 SDK, SQL Server LocalDB/Express/Developer and SSMS, Node.js LTS, Git and Google Chrome.

Trust the local HTTPS development certificate if needed:
```powershell
dotnet dev-certs https --trust
```

## 1. Configure the API

The checked-in `appsettings.json` contains a LocalDB connection-string default and non-secret JWT issuer/audience settings. Keep the actual connection string and JWT signing key in **User Secrets** (not in source control).

From Developer PowerShell:
```powershell
cd backend/SchoolPortal.Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SQL_SERVER;Database=SchoolPortalCodeFirstDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
dotnet user-secrets set "Jwt:Key" "YOUR_RANDOM_SECRET_AT_LEAST_32_CHARACTERS_LONG"
dotnet user-secrets list
```
Replace the example server and secret locally. Never paste or commit the real key. If you already configured User Secrets for this project, keep using those values.

## 2. Create/update the database (Code First migration)

The `InitialCreate` migration and model snapshot are included. From `backend/SchoolPortal.Api`:
```powershell
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update
```
If `dotnet-ef` is already installed, update it only if necessary. In Visual Studio Package Manager Console, the equivalent is `Update-Database`.

For later schema changes, update the C# model first, add a migration, then apply it:
```powershell
dotnet ef migrations add DescriptiveMigrationName
dotnet ef database update
```
Do not use `EnsureCreated()`; this project uses EF Core migrations.

## 3. Run the API with IIS Express

Open `backend/SchoolPortal.sln` in Visual Studio 2022. Set `SchoolPortal.Api` as the startup project, select **IIS Express**, and press F5.

Expected API URL: `https://localhost:44387`
Swagger: `https://localhost:44387/swagger`

The port can differ if Visual Studio changes the IIS Express launch profile. Use the actual API URL in the frontend `.env` file.

## 4. Run the React frontend

From a terminal:
```powershell
cd frontend
Copy-Item .env.example .env
npm install
npm test
npm run build
npm run dev
```
Open `http://localhost:5173`.

For IIS Express, `frontend/.env.example` uses:
```text
VITE_API_URL=https://localhost:44387/api
```
If your IIS Express port differs, update the local `.env` value and restart Vite. The `.env` file is ignored by Git; `.env.example` is safe to commit.

## 5. Test the application manually

1. Register a Teacher and verify Teacher access.
2. As Teacher, create, edit and delete a student record.
3. Sign out and register a Student.
4. Verify the Student can read records but cannot see write controls.
5. Verify direct Student POST/PUT/DELETE requests are rejected by the API with 403.
6. Verify unauthenticated requests receive 401.
7. Verify an expired/invalid token clears the frontend session and returns the user to sign-in.

## 6. Automated tests

### Backend
```powershell
cd backend
dotnet test SchoolPortal.sln
```
The test project includes AuthService, StudentRecordService, RecordsController and role-authorization tests. It uses xUnit, Moq and EF Core InMemory. Coverage includes valid/invalid inputs, duplicate email, invalid login, teacher age/future DOB, CRUD, invalid IDs, missing records, database exceptions and authorization attributes.

### Frontend
```powershell
cd frontend
npm test
```
Jest + React Testing Library tests cover authentication form rendering, Student/Teacher registration, login success/failure, dashboard loading and CRUD behaviour, role-based UI, Axios JWT headers and 401 session handling.

### Selenium E2E
Start SQL Server, the API and the React dev server first. Then:
```powershell
dotnet test e2e/SchoolPortal.E2E/SchoolPortal.E2E.csproj
```
The six browser scenarios cover Student/Teacher registration, login and JWT session validation, wrong-password login, Teacher CRUD, Student read-only access and logout. ChromeDriver is managed by Selenium Manager.

Optional variables:
- `E2E_BASE_URL` — frontend URL (default `http://localhost:5173`)
- `E2E_API_URL` — API base URL without `/api` (default `https://localhost:44387`)
- `E2E_HEADLESS=false` — show the Chrome browser during tests

## 7. Git and GitHub

This repository already has a GitHub remote configured. For future verified changes:
```powershell
git status
git add .
git commit -m "Improve Web App 2 validation and test coverage"
git push
```
Do not run `git init` or add another remote in the existing working repository. Always inspect `git status` before committing.

## Security notes

- Real connection strings and JWT signing keys belong in User Secrets or deployment environment variables.
- `appsettings.Development.json`, `.env`, build output, `node_modules` and test results are excluded by `.gitignore`.
- Do not commit real user data, credentials or secrets.
- The public GitHub repository must never contain a reusable JWT signing key.
