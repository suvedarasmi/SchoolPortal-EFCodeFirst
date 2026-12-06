# Web App 2 — Coverage against the supplied two-page assignment

| Assignment item | Project implementation |
|---|---|
| Visual Studio Community, ASP.NET Core Web API, SQL Server, React | Backend solution and React/Vite frontend |
| Git + GitHub source control | `.gitignore` included; repository can be initialized and pushed by the student |
| EF Core Code First entities and DbContext | `Models/` and `Data/SchoolPortalDbContext.cs` |
| Migrations: add, update and remove | EF CLI workflow documented in README; generate `InitialCreate` locally |
| Fluent API / Data Annotations and relationships | Fluent API constraints, unique email index, precision, FK/navigation property; DTO validation attributes |
| Seed data | `HasData` provides two initial student records through the initial migration |
| Backend xUnit + Moq | Auth service tests and repository-mocked CRUD service tests |
| Arrange–Act–Assert | Used in backend unit tests |
| Frontend Jest + React Testing Library | Auth form and Dashboard tests |
| API success and error response handling | Dashboard tests cover successful GET/create and failed GET |
| Student/Teacher role-based UI | Dashboard renders CRUD controls only for Teacher |
| Selenium WebDriver with C# and xUnit | Four browser E2E tests |
| Registration/login | Browser registration and dashboard assertion |
| Teacher CRUD via browser | Browser creates, edits and deletes a student record |
| Student read-only enforcement | Browser verifies no create/delete UI; API also protects mutation routes by role |
| Logout | Browser test signs out and verifies login view |
| IIS Express / local IIS deployment | IIS Express profile and deployment instructions included |
| JWT and password hashing | JWT role claims and BCrypt hashes |
| Student read-only; Teacher CRUD | Enforced on API endpoints, not only in React |

## Important execution notes
- Run `dotnet ef migrations add InitialCreate` and `dotnet ef database update` before first launch.
- Selenium tests require the API, SQL Server and React frontend to be running. They create unique accounts; the CRUD test removes its temporary record.
- Teacher self-registration is enabled for assignment demonstration; production teacher provisioning should be restricted.
- Tests are supplied but have not been executed in the packaging environment. Run all three test suites locally before submission and retain the results.
