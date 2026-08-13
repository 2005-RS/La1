## 1. N-Layer branch baseline

- [x] 1.1 Split the active backend into `HackerRank1.Api`, `HackerRank1.BusinessLogic`, `HackerRank1.DataAccess`, and `HackerRank1.Entities`
- [x] 1.2 Move controllers, services, repositories, EF Core context, migrations, entities, DTOs, and settings into their corresponding layer projects
- [x] 1.3 Keep the solution wired through project references that reflect N-Layer dependency flow

## 2. Behavior preservation

- [x] 2.1 Preserve the current auth flow and protected catalog endpoints
- [x] 2.2 Preserve PostgreSQL/Supabase integration and the existing migration history
- [x] 2.3 Keep controllers free of direct `DbContext` queries

## 3. Branch hardening

- [x] 3.1 Add an OpenSpec change that documents the N-Layer branch structure and constraints
- [x] 3.2 Clean up obsolete duplicate test/project artifacts that no longer represent the active solution
- [x] 3.3 Validate the branch using the repository-local NuGet cache and no-restore build/test commands
