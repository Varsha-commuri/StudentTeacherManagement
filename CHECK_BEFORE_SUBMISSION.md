# Verification checklist

- [ ] SQL scripts execute successfully in SSMS.
- [ ] Connection string points to your SQL Server instance.
- [ ] JWT key changed to a private 32+ character development key.
- [ ] API launches in Visual Studio using IIS Express.
- [ ] Register Teacher and Student accounts.
- [ ] Teacher can create, edit, delete; Student cannot.
- [ ] Backend tests pass with `dotnet test`.
- [ ] Frontend tests pass with `npm test` from `frontend`.
- [ ] Git repository contains source, SQL scripts, tests, and README; no secrets or bin/obj/node_modules.

Note: The package has been assembled and structurally checked in this environment. This environment does not have the .NET SDK, SQL Server, IIS Express, or Chrome installed, so an end-to-end Windows build/run cannot be truthfully certified here. Follow README and run the verification commands on your Windows machine.

## Build fix (December 2026)
The unit-test project must pass `CancellationToken.None` to controller actions because the action methods require a CancellationToken argument. The supplied StudentsControllerTests.cs has been corrected accordingly.

## Existing SQL Server databases
The database setup script is safe to re-run for the tables defined by this project: it checks whether `dbo.Users` and `dbo.StudentRecords` already exist before creating them. This project uses `dbo.StudentRecords` (not `dbo.Students`) for CRUD. If your database already has a `dbo.Students` table, do not delete or rename it; run `database/01_CreateDatabase.sql` from this project to add the missing `dbo.StudentRecords` table if needed, then run `database/02_SeedData.sql`.
