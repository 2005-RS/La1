## Overview

This branch converts the backend into a Vertical Slice monolith. Instead of separate projects for API, business logic, data access, and entities, the active application is centered on one ASP.NET Core project with feature folders for `Users`, `Libraries`, and `Books`, plus shared infrastructure folders for technical concerns.

## Structure

Primary layout:

- `src/HackerRank1.Api/Features/Users`
- `src/HackerRank1.Api/Features/Libraries`
- `src/HackerRank1.Api/Features/Books`
- `src/HackerRank1.Api/Infrastructure/Auth`
- `src/HackerRank1.Api/Infrastructure/Configuration`
- `src/HackerRank1.Api/Infrastructure/Persistence`

Supporting projects:

- `LibraryService.Integration.Test` remains as the test project.

## Key Decisions

1. Preserve the route surface and DTO semantics so the branch change is architectural, not behavioral.
2. Keep one application project active in the solution to make the feature-first layout obvious.
3. Reuse the existing EF migration history by relocating it into the application's shared persistence infrastructure.
4. Continue validating with the repository-local package cache at `..\..\.nuget\packages`.

## Migration Preservation Strategy

- Keep the existing `InitialCreate` and `AddAuth` migrations.
- Keep the `LibraryContext` type name stable so EF history stays aligned with the current schema.
- Move migrations into the application's infrastructure namespace without regenerating them.
- Do not rename or recreate the `Libraries`, `Books`, or `Users` tables.

## Verification

- `dotnet restore HackerRank1.sln --packages ..\..\.nuget\packages`
- `dotnet build HackerRank1.sln --no-restore -p:RestorePackagesPath=..\..\.nuget\packages`
- `dotnet test HackerRank1.sln --no-build --no-restore -p:RestorePackagesPath=..\..\.nuget\packages`
