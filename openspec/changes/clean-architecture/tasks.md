## 1. Project structure

- [x] 1.1 Rename the active layer projects to `HackerRank1.Application`, `HackerRank1.Domain`, and `HackerRank1.Infrastructure`
- [x] 1.2 Move entities, repository abstractions, security abstractions, and persistence code into their Clean Architecture ownership boundaries
- [x] 1.3 Update the solution and project references to reflect the new project names and dependency direction

## 2. Behavior preservation

- [x] 2.1 Keep controllers thin and preserve the current users, libraries, and books endpoint behavior
- [x] 2.2 Preserve the `LibraryContext`, EF Core migrations, and existing Supabase/PostgreSQL table names
- [x] 2.3 Keep the integration tests aligned with the same HTTP contracts and authentication flow

## 3. Branch hardening

- [x] 3.1 Add a dedicated OpenSpec change for the Clean Architecture branch
- [x] 3.2 Verify the branch with restore, build, tests, and migration listing against the shared local NuGet cache
- [x] 3.3 Keep Swagger startup and dependency injection working after the refactor
