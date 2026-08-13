## Overview

This branch formalizes the current multi-project backend as the N-Layer implementation. The refactor keeps runtime behavior stable and treats the existing split into API, business logic, data access, and entities as the canonical layering model for the repository.

## Architecture

The branch uses four projects:

- `HackerRank1.Api`: ASP.NET Core presentation, dependency injection, JWT/auth middleware, Swagger, and HTTP controllers.
- `HackerRank1.BusinessLogic`: orchestration services plus token and password helpers.
- `HackerRank1.DataAccess`: `LibraryContext`, repositories, EF Core migrations, and PostgreSQL/Supabase integration.
- `HackerRank1.Entities`: entities, DTOs, and configuration models shared by the other layers.

Dependency direction:

- `Api -> BusinessLogic`
- `BusinessLogic -> DataAccess`
- `BusinessLogic -> Entities`
- `DataAccess -> Entities`

## Key Decisions

1. Preserve the existing endpoint behavior instead of redesigning the API surface for this branch.
2. Keep repositories and EF Core in `DataAccess` because that is the main differentiator versus the old single-project layout.
3. Keep the current migration chain intact so Supabase schema objects are not recreated or renamed accidentally.
4. Validate with a repository-local NuGet cache at `.\.nuget\packages`, then build/test with `--no-restore` so the branch is reproducible in this environment.

## Cleanup Scope

- The obsolete pre-layered `HackerRank1/` project tree is removed from the active solution path.
- The duplicate legacy integration-test project is not part of the active solution and should not remain the branch's source of truth.

## Verification

- `dotnet restore HackerRank1.sln --packages .\.nuget\packages`
- `dotnet build HackerRank1.sln --no-restore -p:RestorePackagesPath=.\.nuget\packages`
- `dotnet test HackerRank1.sln --no-build --no-restore -p:RestorePackagesPath=.\.nuget\packages`
