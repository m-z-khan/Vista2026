# Vista trainer model API

ASP.NET Core Web API for Vista Wholesalers' internal trainer, category, and session data model. The solution targets .NET 10 and is intended for Visual Studio 2026.

## Open and run

1. Open `Vista.sln` in Visual Studio 2026.
2. Restore NuGet packages and build the solution.
3. Set `Vista.Api` as the startup project.
4. Run the `https` profile. Swagger UI opens at `https://localhost:7288/swagger`.

The EF Core context stores `vista.trainers.db` in the current user's Documents folder. To regenerate it in Visual Studio's Package Manager Console:

```powershell
Update-Database
```

The repository also contains `Database/vista.trainers.db`, a generated verification copy of the initial database.
