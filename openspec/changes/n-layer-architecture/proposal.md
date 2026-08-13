## Why

El backend ya fue separado físicamente en proyectos por capas, pero esa reorganización aún no está formalizada como una variante arquitectónica propia lista para entregar. Hace falta dejar una rama N-Layer explícita, documentada y validada para compararla con las variantes Vertical Slice y Clean Architecture sin cambiar el comportamiento de la API.

## What Changes

- Preserve the current HTTP behavior for users, authentication, libraries, and books while treating the multi-project split as the official N-Layer implementation.
- Keep the solution organized into `HackerRank1.Api`, `HackerRank1.BusinessLogic`, `HackerRank1.DataAccess`, and `HackerRank1.Entities` with dependencies flowing inward from presentation to persistence.
- Keep controllers thin, keep orchestration in services, and keep `LibraryContext`, repositories, and EF Core migrations inside the data-access layer.
- Add an architecture-focused OpenSpec change that documents the structural constraints for the N-Layer branch.
- Remove or stop relying on the obsolete pre-refactor API project layout and the outdated duplicate integration-test project structure.

## Capabilities

### New Capabilities
- `backend-architecture`: Defines the required project boundaries, dependency rules, and preservation rules for the N-Layer backend branch.

### Modified Capabilities

None.

## Impact

- Affected code: `HackerRank1.sln`, `src/HackerRank1.Api`, `src/HackerRank1.BusinessLogic`, `src/HackerRank1.DataAccess`, `src/HackerRank1.Entities`, and integration tests.
- API impact: no endpoint or authentication behavior changes are intended in this branch beyond the behavior already present in the refactored codebase.
- Database impact: existing EF Core migrations and Supabase/PostgreSQL integration remain in the data-access layer without schema recreation.
- Delivery impact: this branch becomes the baseline implementation branch for the other architectural variants.
