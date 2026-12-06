# Web App 2 - coverage against the assignment (EF Code First)

| Assignment requirement | Where it is implemented |
|---|---|
| Visual Studio, ASP.NET Core Web API, SQL Server, React | `backend/` solution, `frontend/` Vite app |
| Platform: Windows web app, .NET, IIS Express | `launchSettings.json` IIS Express profile; README sections 3 and 7 |
| Git + GitHub (check-in/out, push/pull) | `.gitignore`, README section 8 (**you must commit and push**) |
| EF Core Code First, models first, EF generates the schema | `Models/`, `Data/SchoolPortalDbContext.cs`, `Migrations/` |
| Migrations: Add-Migration, Update-Database, Remove-Migration | `InitialCreate` included; all commands in README section 2 |
| DbContext with relationships, constraints, seed data (Fluent API) | `OnModelCreating`: required/length rules, unique email index, `decimal(5,2)`, FK with `SetNull`, `HasData` (2 records) |
| Connection string in appsettings.json | `appsettings.json` (`DefaultConnection`) |
| JWT, role-based authorization, hashed passwords | `TokenService`, `[Authorize(Roles="Teacher")]`, BCrypt in `AuthService` |
| Registration: Name, DOB, Designation (Teacher/Student), Email, Password | `RegisterRequest`, `AuthForm` (Designation dropdown) |
| CRUD (Teacher), Read (Student and Teacher) | `RecordsController`, `StudentRecordService`, `Dashboard.jsx` |
| React + Axios, JWT sent in HTTP headers, role-based UI | `api/client.js` request interceptor, `Dashboard.jsx` (Teacher vs Student) |
| Backend xUnit + Moq, AAA, mock repository, >= 5 tests: valid, edge/invalid, exceptions | `SchoolPortal.Tests` (40 cases) |
| Backend: role-based access (Students cannot CRUD, Teachers can) | `RoleAuthorizationTests` |
| Frontend Jest + RTL, >= 2 components/services; success, error, role-based visibility | `frontend/src/__tests__` (34 tests) |
| Selenium WebDriver in C# + xUnit, separate project, >= 4 tests, Chrome | `e2e/SchoolPortal.E2E` (6 tests) |
| Selenium: registration (Student and Teacher) | `UserCanRegisterAsStudentAndAsTeacher` |
| Selenium: login and JWT session validation | `LoginStoresAJwtSession_...`, `LoginWithAWrongPassword...` |
| Selenium: Teacher CRUD via UI | `TeacherCanCreateUpdateAndDeleteRecord` |
| Selenium: Student read-only (buttons hidden) | `StudentHasReadOnlyAccess` |
| Selenium: logout | `UserCanLogout` |
| Local IIS deployment | README section 7 |

## Before you submit
- [ ] `dotnet ef database update` succeeds and the seed records appear
- [ ] `dotnet test` (backend) and `npm test` (frontend) pass on your machine
- [ ] With the API and React app running, the Selenium tests pass
- [ ] Commit and push to GitHub and add the repository link to your submission
- [ ] Zip WITHOUT `bin`, `obj`, `.vs`, `node_modules`, `dist`
