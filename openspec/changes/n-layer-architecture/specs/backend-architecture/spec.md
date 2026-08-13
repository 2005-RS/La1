## Purpose

Define the required N-Layer structure for the backend while preserving the current API behavior, persistence model, and authentication flow.

## ADDED Requirements

### Requirement: The solution SHALL expose explicit N-Layer boundaries
The backend SHALL be organized into distinct presentation, business-logic, data-access, and entities projects so that the architectural intent is visible from the solution structure.

#### Scenario: Solution structure is inspected
- **WHEN** a developer opens the solution
- **THEN** the solution contains dedicated projects for `Api`, `BusinessLogic`, `DataAccess`, and `Entities`

#### Scenario: Dependency direction is inspected
- **WHEN** project references are reviewed
- **THEN** the API project depends on business logic
- **THEN** the business-logic project depends on data access and entities
- **THEN** the data-access project depends on entities
- **THEN** the entities project has no dependency on API, business logic, or EF Core infrastructure

### Requirement: The N-Layer branch SHALL preserve current API behavior
The architectural split MUST NOT remove the authenticated user flow or the catalog endpoints that already exist in the refactored backend.

#### Scenario: Authentication endpoints are reviewed
- **WHEN** the presentation layer is inspected
- **THEN** the branch exposes user registration and login endpoints
- **THEN** successful login still returns a bearer token response

#### Scenario: Catalog endpoints are reviewed
- **WHEN** libraries and books endpoints are inspected
- **THEN** controllers continue exposing the current libraries and nested books routes
- **THEN** protected catalog routes still require authorization

### Requirement: Persistence concerns SHALL stay in the data-access layer
Entity Framework Core integration MUST remain isolated in the data-access layer for the N-Layer variant.

#### Scenario: Persistence assets are inspected
- **WHEN** a developer reviews the persistence project
- **THEN** `LibraryContext`, EF Core migrations, and repository implementations are located in the data-access layer

#### Scenario: Controller access patterns are inspected
- **WHEN** controller code is reviewed
- **THEN** controllers do not query `LibraryContext` directly
- **THEN** controllers interact with the application through injected services
