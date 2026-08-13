## Purpose

Define the required Clean Architecture structure for the backend while preserving the current API behavior, authentication flow, Swagger support, and database schema.

## ADDED Requirements

### Requirement: The backend SHALL separate core layers by responsibility
The Clean Architecture branch SHALL organize the backend into presentation, application, domain, and infrastructure projects with dependencies pointing inward toward abstractions and domain models.

#### Scenario: Source tree is inspected
- **WHEN** a developer reviews the solution structure
- **THEN** the backend contains distinct API, application, domain, and infrastructure projects
- **THEN** the API layer depends on application services instead of directly on EF Core persistence

#### Scenario: Application orchestration is reviewed
- **WHEN** a developer inspects library, book, or authentication use cases
- **THEN** application services depend on repository or security abstractions
- **THEN** infrastructure provides the concrete EF Core and token or password implementations

### Requirement: The Clean Architecture branch SHALL preserve current runtime behavior
Changing the internal project boundaries MUST NOT change the currently exposed behavior of authentication, libraries, books, or Swagger discovery.

#### Scenario: Authentication behavior is exercised
- **WHEN** a client registers and logs in
- **THEN** user registration still creates a user account
- **THEN** successful login still returns a bearer token response

#### Scenario: Catalog behavior is exercised
- **WHEN** a client calls libraries and books endpoints
- **THEN** the routes remain the same as in the baseline branch
- **THEN** protected catalog endpoints still require authorization

#### Scenario: API documentation is exercised
- **WHEN** the application starts in development
- **THEN** Swagger remains available for the current endpoints

### Requirement: Persistence history SHALL remain aligned with the current database
The infrastructure layer MUST preserve the existing EF Core migration history and current table schema so the branch does not recreate, rename, or delete Supabase-managed tables.

#### Scenario: Migration assets are reviewed
- **WHEN** a developer inspects the infrastructure project
- **THEN** the existing migration files remain present under the infrastructure layer
- **THEN** the `LibraryContext` type name remains stable for EF Core history tracking

#### Scenario: Migration metadata is listed
- **WHEN** the branch runs EF Core migration listing
- **THEN** the existing `InitialCreate` and `AddAuth` migrations remain discoverable without creating a new migration
