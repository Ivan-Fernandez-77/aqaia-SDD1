# Phase 0 Quickstart

## Prerequisites

- .NET 10 SDK
- Node.js compatible with React 19
- SQL Server LocalDB available on localhost
- Windows Authentication enabled for the development and test environment
- A SQL Server LocalDB connection string in the development environment
- Database connection strings and all secrets are supplied through application settings
  or development/host secret configuration, never by source-code literals
- The database connection string is read from
  `ConnectionStrings/EventPassConnectionString`

## Start and Validate the Foundation

1. Restore the API solution dependencies.
2. Apply the foundation database initialization/migration.
3. Start the API and confirm that health/readiness is available.
4. Start the React development server and confirm that the shell renders.
5. Run the prescribed build, type-check, lint, unit, integration, and contract commands.

## Validation Scenarios

### Fixed data

- Confirm exactly 3 activities and 8 sessions exist after fresh pilot initialization.
- Confirm every fresh session starts with 0 registrations.
- Confirm the 2/4/2 session distribution by activity.

### Persistence

- Restart the API and dependent application components normally.
- Confirm shared registration state remains and is not reset.
- Confirm two identical attendee names remain independent registration records once
  later mutation data is used.

### Scope

- Confirm no create, edit, or delete registration workflow exists in Phase 0.
- Confirm the frontend shell does not perform business-rule or data-access operations.
- Confirm public foundation contracts are exposed through the API and documented in OpenAPI.

### Quality

- Confirm build, type-check, lint, unit, integration, and contract checks produce
  reproducible pass/failure results.
- Confirm foundation test coverage includes fixed initialization, independent identities,
  persistence boundaries, and capacity data invariants.
- Run `dotnet build EventPass.slnx --no-restore` and confirm 0 warnings and 0 errors.
- Run `dotnet test EventPass.slnx --no-build` and confirm all foundation tests pass.
- Run `scripts/verify-nuget.ps1` and confirm no vulnerable NuGet packages remain.
- Run `scripts/phase1.ps1` for restore, build, tests, and formatting validation.
