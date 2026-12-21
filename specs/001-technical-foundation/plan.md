# Implementation Plan: Technical Foundation

**Branch**: `001-technical-foundation` | **Date**: 2026-12-21 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-technical-foundation/spec.md`

## Summary

Establish the minimum EventPass foundation for later vertical slices. The phase creates
the ASP.NET Core API, React frontend, SQL Server LocalDB on localhost with Windows
Authentication, fixed catalogue/domain
model, repository boundaries, OpenAPI contract, and repeatable test/quality tooling.
It deliberately excludes catalogue and registration workflows.

## Technical Context

**Language/Version**: C# 14 with .NET 10; TypeScript 5.x with React 19

**Primary Dependencies**: ASP.NET Core Web API, Entity Framework Core, SQL Server
LocalDB on localhost with Windows Authentication,
React 19, Bootstrap, Vite or the project-selected React build tool

**Package Management**: Central Package Management (CPM) MUST be used for all NuGet
packages in the solution through a root `Directory.Packages.props` file. Package
versions MUST be declared centrally, and project files MUST not repeat package
versions.

**NuGet Security Auditing**: NuGet security audits MUST report only Low or None severity
vulnerabilities. The solution MUST NOT be approved with Moderate, High, or Critical
package vulnerability findings. Audit configuration MUST include NuGet auditing in all
dependency modes and repository build scripts MUST fail on Moderate, High, or Critical
findings.

**Compilation Warnings**: The solution MUST compile with zero warnings. Repository build
scripts MUST treat compiler and analyzer warnings as errors, and approval MUST be blocked
until every warning is resolved or explicitly removed by the project configuration.

**Storage**: SQL Server LocalDB on localhost, accessed through Windows Authentication
and Entity Framework Core with the repository pattern

**Configuration and Secrets**: Database connection strings and all secrets MUST be
externalized. They MUST be read from application settings and the development/host
secret configuration; no connection string or secret MAY be hardcoded in source code,
project files, migrations, tests, documentation examples, or generated output.
The database connection string MUST use the settings path
`ConnectionStrings/EventPassConnectionString` and MUST NOT be committed or hardcoded.

**Testing**: ASP.NET test infrastructure with unit and integration tests; React/Vitest
or project-selected TypeScript test infrastructure; build, type-check, and lint checks

**Target Platform**: Windows desktop and mobile web clients; ASP.NET Core API and
SQL Server LocalDB on localhost

**Project Type**: Web application with a React frontend and ASP.NET Core Web API

**Performance Goals**: Support the pilot foundation and 20-concurrent-user target in
later acceptance testing; no Phase 0 latency threshold is introduced

**Constraints**: API-first architecture, presentation-only frontend, repository pattern,
EF Core, SQL Server LocalDB on localhost with Windows Authentication, feature-based
folders, Central Package Management for all NuGet dependencies, Dependency Injection,
async I/O, and no
automatic reset/archive/delete behavior

**Scale/Scope**: Exactly 3 activities, 8 sessions, 10 places per session, and
shared registration data

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- PASS - API-first architecture: fixed data and later business rules remain in the API.
- PASS - Presentation-only frontend: the React shell does not own catalogue or booking
  business state.
- PASS - Code quality: solution boundaries separate API, application, domain, persistence,
  and presentation responsibilities.
- PASS - Documented APIs: the foundation contract is documented with OpenAPI.
- PASS - Testing: unit and integration infrastructure are required deliverables.
- PASS - Accessible experiences: the constitution applies; no interaction workflow is
  implemented in Phase 0, so shell design and tooling preserve later accessibility checks.

## Project Structure

### Documentation (this feature)

```text
specs/001-technical-foundation/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── contracts/
```

### Source Code (repository root)

```text
Directory.Packages.props
src/
├── EventPass.Api/
│   ├── Features/
│   └── Program.cs
├── EventPass.Application/
│   └── Abstractions/
├── EventPass.Domain/
│   └── Catalog/
├── EventPass.Infrastructure/
│   ├── Persistence/
│   └── Repositories/
└── EventPass.Web/
    ├── src/
    └── package.json

tests/
├── EventPass.Api.IntegrationTests/
├── EventPass.Application.UnitTests/
├── EventPass.Domain.UnitTests/
└── EventPass.Infrastructure.IntegrationTests/
```

**Structure Decision**: Use a web application with separate API and frontend roots,
plus feature-based API folders and architectural domain/application/infrastructure
boundaries. The frontend contains only the shell and presentation concerns in this phase.
All NuGet package versions MUST be centrally managed from the solution-root
`Directory.Packages.props`; individual project files declare package references without
version attributes.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Repository pattern | Phase 0 must establish an explicit persistence boundary for later data operations. | Direct database access would leak SQL Server LocalDB and EF concerns outside the domain/application boundaries. |

## Post-Design Constitution Re-check

All Phase 1 artifacts remain within the constitution:

- API and persistence ownership remain in the backend.
- React remains a shell without business-rule or shared-data ownership.
- Repository and EF Core boundaries are explicit.
- Public foundation contracts are documented.
- Test and quality deliverables are established in Phase 0 rather than deferred.
- The design defines no user accounts, roles, activity administration, change history,
  or registration mutation workflow.

## Phase 0 Requirement Traceability

The implementation plan uses the authoritative requirement identifiers from
`docs/requeriments/EventPass_Requirements_v1.4.md`:

- FR-004, FR-005, FR-006A-006D, FR-016B, FR-017, FR-029
- FR-031A-031C, FR-042A-042B
- NFR-008, NFR-010-013
- SEC-004-005, SEC-007
