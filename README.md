# Student–Teacher Management System

A Windows-friendly ASP.NET Core Web API + ADO.NET + SQL Server + AngularJS application. The solution intentionally uses raw parameterized SQL; Entity Framework is not used.

## Requirements
- Visual Studio 2022 with **ASP.NET and web development** workload
- .NET 8 SDK
- SQL Server Express/Developer and SQL Server Management Studio (SSMS)
- Node.js 18+ and npm (for Jasmine/Karma tests)

## 1. Create the database
1. Open SSMS and connect to your local SQL Server instance (commonly `localhost\SQLEXPRESS` or `(localdb)\MSSQLLocalDB`).
2. Open `database/01_CreateDatabase.sql` and execute it.
3. Open `database/02_SeedData.sql` and execute it. It inserts two demo records. Registration is used to create user accounts; no insecure default passwords are seeded.

## 2. Configure the connection string and JWT key
Open `src/StudentTeacher.Api/appsettings.Development.json` and change `ConnectionStrings:DefaultConnection` to match your SQL Server instance. Example for LocalDB:

`Server=(localdb)\MSSQLLocalDB;Database=StudentTeacherDb;Trusted_Connection=True;TrustServerCertificate=True;`

Change `Jwt:Key` to a private random key of at least 32 characters. Do not commit real secrets to GitHub. For a local-only assignment, Development settings are acceptable; for deployment use user-secrets/environment variables.

## 3. Run the API and website
1. Open `StudentTeacherManagement.sln` in Visual Studio 2022.
2. Set `StudentTeacher.Api` as the startup project.
3. Ensure the launch profile `IIS Express` is selected and press F5. Alternatively use `https://localhost:7001` / `http://localhost:5001` with the project profile (ports can vary).
4. Browse to the root URL. The AngularJS app is served from `wwwroot`.
5. API documentation is available at `/swagger` in Development.

If IIS Express HTTPS reports a certificate warning, trust the ASP.NET Core development certificate from a Developer PowerShell: `dotnet dev-certs https --trust`.

## 4. Register and test roles
- Register a Teacher using `/` → Register and select Teacher.
- Register a Student using `/` → Register and select Student.
- Log in as Teacher: create, edit and delete records.
- Log in as Student: list/detail are available; create/edit/delete controls are hidden and API write routes return 403.

The first account can register either role for this classroom demo. In a real production system, public self-selection of Teacher is unsafe: teacher accounts must be provisioned or approved by an administrator.

## 5. Run backend unit tests
From the solution folder:

```powershell
dotnet restore
dotnet test .	ests\StudentTeacher.Tests\StudentTeacher.Tests.csproj
```

Tests use Moq and do not connect to SQL Server. They cover create/read/update/delete, validation, not-found, repository/database exception handling and authorization metadata.

## 6. Run frontend unit tests
From `frontend`:

```powershell
npm install
npm test
```

Karma launches ChromeHeadless. If Chrome is not found, install Google Chrome or set `CHROME_BIN` to your Chrome executable before running tests.

## 7. Git workflow
```powershell
git init
git add .
git commit -m "Initial Student Teacher Management System"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/YOUR-REPOSITORY.git
git push -u origin main
```

## Important implementation notes
- ADO.NET repository uses `SqlConnection`, `SqlCommand`, `SqlDataReader`, and parameterized commands.
- Passwords are stored as PBKDF2-SHA256 salted hashes, never plaintext.
- JWT validation is enabled; the API derives the role from signed claims, not from request data.
- All write endpoints have `[Authorize(Roles = "Teacher")]`; read endpoints allow both authenticated roles.
- Frontend role-based visibility is for usability only. Backend authorization is the security boundary.
- The test project mocks `IStudentRepository`, so tests are isolated from SQL Server.
- SQL Server must be running for registration, login and live CRUD to work.
