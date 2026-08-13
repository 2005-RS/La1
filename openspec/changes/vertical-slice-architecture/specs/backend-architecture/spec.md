## Purpose

Define the required Vertical Slice structure for the backend while preserving the current API behavior, authentication flow, and database schema.

## ADDED Requirements

### Requirement: The backend SHALL be organized by feature slices
The Vertical Slice branch SHALL group code by functional area so that each major feature owns its HTTP endpoint, contracts, orchestration, and persistence access close together.

#### Scenario: Source tree is inspected
- **WHEN** a developer reviews the application project
- **THEN** the source tree contains separate feature areas for users, libraries, and books

#### Scenario: A feature is implemented
- **WHEN** a developer opens a feature area
- **THEN** the feature contains the request/response contracts and application logic needed for that feature
- **THEN** the developer does not need to navigate separate layer projects to understand the main feature flow

### Requirement: Shared infrastructure SHALL remain centralized
Cross-cutting technical concerns MUST stay in a shared infrastructure area even though feature logic is grouped by slice.

#### Scenario: Shared technical concerns are reviewed
- **WHEN** a developer inspects persistence and authentication setup
- **THEN** EF Core context, migrations, JWT configuration, and security helpers are stored in shared infrastructure folders

#### Scenario: A feature needs persistence
- **WHEN** a feature accesses the database
- **THEN** it uses the shared infrastructure context and preserves the existing tables and migrations

### Requirement: The Vertical Slice branch SHALL preserve current API behavior
Changing the code organization MUST NOT change the currently exposed behavior of authentication, libraries, and books endpoints.

#### Scenario: Authentication behavior is exercised
- **WHEN** a client registers and logs in
- **THEN** the branch still supports user registration
- **THEN** successful login still returns a bearer token response

#### Scenario: Catalog behavior is exercised
- **WHEN** a client calls libraries and books endpoints
- **THEN** the routes remain the same as in the baseline branch
- **THEN** protected catalog endpoints still require authorization
