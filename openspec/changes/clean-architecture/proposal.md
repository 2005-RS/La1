## Why

La comparaciOn arquitectOnica del backend aUn estA incompleta porque faltaba una variante basada en Clean Architecture. Esta rama debe permitir evaluar una separaciOn mAs estricta entre dominio, aplicaciOn, infraestructura y API sin cambiar endpoints, autenticaciOn ni el esquema existente en Supabase.

## What Changes

- Reorganize the active backend into `HackerRank1.Api`, `HackerRank1.Application`, `HackerRank1.Domain`, and `HackerRank1.Infrastructure` projects with inward-pointing dependencies.
- Move domain entities to the domain project, repository contracts and service contracts to the application project, and EF Core persistence plus security helpers to the infrastructure project.
- Preserve the current HTTP routes, Swagger setup, authentication flow, and EF Core migration history while changing only the internal structure.
- Keep the existing integration tests working against the same API behavior after the project and namespace moves.
- Add a dedicated OpenSpec change that documents the Clean Architecture branch, including migration-preservation and verification steps.

## Capabilities

### New Capabilities
- `backend-architecture`: Defines the required Clean Architecture structure and preservation rules for this backend branch.

### Modified Capabilities

None.

## Impact

- Affected code: `HackerRank1.sln`, `src/HackerRank1.Api`, `src/HackerRank1.Application`, `src/HackerRank1.Domain`, `src/HackerRank1.Infrastructure`, integration tests, and branch-local OpenSpec artifacts.
- API impact: no route or authentication contract changes are intended for users, libraries, or books.
- Database impact: the existing `InitialCreate` and `AddAuth` migrations stay in source control and the Supabase/PostgreSQL tables are preserved.
- Delivery impact: this branch becomes the Clean Architecture alternative alongside the N-Layer and Vertical Slice branches.
