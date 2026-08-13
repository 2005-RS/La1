## 1. Feature-first structure

- [x] 1.1 Reorganize the active backend so the application is grouped by `Users`, `Libraries`, and `Books` slices
- [x] 1.2 Move shared technical concerns into application-level infrastructure folders
- [x] 1.3 Reduce the active solution to the web project and integration tests

## 2. Behavior preservation

- [x] 2.1 Preserve the current authentication flow and protected catalog endpoints
- [x] 2.2 Preserve the EF Core migration history and Supabase/PostgreSQL schema
- [x] 2.3 Keep the integration tests targeting the same HTTP behavior

## 3. Branch hardening

- [x] 3.1 Add a dedicated OpenSpec change for the Vertical Slice branch
- [x] 3.2 Remove inherited N-Layer artifacts and obsolete layer projects from this branch
- [x] 3.3 Validate the branch with the shared local NuGet cache and no-restore build/test commands
