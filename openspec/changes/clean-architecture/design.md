## Context

See `proposal.md` for motivation. The current backend already works and has migration history that matches the active Supabase/PostgreSQL schema, so this branch must focus on internal dependency direction rather than behavior changes. The codebase currently targets .NET 8.0 in practice, and this branch should preserve that baseline instead of performing a separate framework downgrade.

## Goals / Non-Goals

**Goals:**

- Enforce a clear dependency flow of `Api -> Application -> Domain` with `Infrastructure` implementing application abstractions.
- Keep controllers thin by delegating orchestration to application services and by avoiding direct EF Core usage from the presentation layer.
- Preserve the existing EF Core context name, migrations, and table names so the current Supabase schema remains aligned.
- Keep integration tests and Swagger operational after project moves and namespace updates.

**Non-Goals:**

- Redesign endpoint contracts or add new business features.
- Replace EF Core, Npgsql, Swagger, or the current authentication mechanism.
- Generate a new migration or rename existing database tables.

## Decisions

1. Keep four active projects in the solution.
   Rationale: a separate `Api`, `Application`, `Domain`, and `Infrastructure` layout makes the architecture visible in the solution itself and keeps dependency direction explicit.
   Alternative considered: keeping one project with folders only. Rejected because that better fits the Vertical Slice branch than this one.

2. Place repository interfaces and security abstractions in `HackerRank1.Application`.
   Rationale: application services must depend on abstractions, and infrastructure can then implement those contracts without creating circular references.
   Alternative considered: placing repository interfaces in domain. Rejected because the current use cases are application-oriented orchestration concerns rather than pure domain contracts.

3. Preserve `LibraryContext` and the existing migration files in `HackerRank1.Infrastructure`.
   Rationale: moving the files without regenerating them keeps EF history aligned with the current database and avoids accidental table recreation.
   Alternative considered: recreating migrations under new names. Rejected because it risks drift against the already deployed Supabase schema.

4. Keep DTO mapping manual inside controllers.
   Rationale: the current API is small and manual mapping avoids introducing extra libraries or hidden coupling during a structural refactor.
   Alternative considered: adding AutoMapper or similar. Rejected as unnecessary for the current scope.

## Risks / Trade-offs

- Namespace and project renames can silently break references -> Mitigation: update the solution, project references, controllers, tests, and migrations together, then validate with build and tests.
- Migration namespaces moved to infrastructure could drift from EF metadata -> Mitigation: preserve migration class names, timestamps, `LibraryContext`, and table names without generating new migrations.
- Clean Architecture can tempt extra redesign -> Mitigation: keep behavior identical and limit edits to dependency direction, namespaces, and folder ownership.

## Migration Plan

1. Move entities, services, repositories, and configuration into their Clean Architecture projects without changing endpoint behavior.
2. Update namespaces, project references, and the solution file to reflect the new project names and paths.
3. Preserve migration source files by relocating them into `HackerRank1.Infrastructure.Migrations` without regenerating or renaming them.
4. Validate with `dotnet restore`, `dotnet build`, `dotnet test`, and `dotnet ef migrations list` using the shared local package cache.
5. If any migration drift appears, stop and fix the code organization rather than applying schema changes to the database.

## Open Questions

None.
