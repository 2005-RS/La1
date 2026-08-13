## Why

La variante N-Layer ya existe como una rama estable, pero todavía hace falta una organización alternativa centrada en features para comparar estilos arquitectónicos sin perder comportamiento. Esta rama debe mostrar el mismo backend como un vertical slice monolith: cada funcionalidad agrupa endpoint, contratos, lógica y persistencia cercana a la feature.

## What Changes

- Reorganize the backend into feature slices inside the web project, grouping `Users`, `Libraries`, and `Books` by use case instead of by technical layer.
- Keep shared concerns such as JWT configuration, password hashing, EF Core context, and migrations under a shared `Infrastructure` area inside the same application project.
- Preserve the current API routes, authentication behavior, and database schema while changing only the internal organization.
- Reduce the active solution to the web project plus integration tests so the branch clearly represents the vertical-slice style.
- Add a dedicated OpenSpec change that documents the branch constraints and feature-first layout.

## Capabilities

### New Capabilities
- `backend-architecture`: Defines the required feature-slice organization and preservation rules for the Vertical Slice backend branch.

### Modified Capabilities

None.

## Impact

- Affected code: `HackerRank1.sln`, `src/HackerRank1.Api`, integration tests, and branch-local OpenSpec artifacts.
- API impact: no HTTP contract changes are intended; users, libraries, and books keep the same routes and auth requirements.
- Database impact: EF Core migrations and Supabase/PostgreSQL schema remain preserved under the new in-project infrastructure layout.
- Delivery impact: this branch becomes the feature-oriented alternative to the N-Layer branch.
