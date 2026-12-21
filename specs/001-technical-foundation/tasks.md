# Tasks: Technical Foundation

**Input**: Design documents from `/specs/001-technical-foundation/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/,
quickstart.md

**Organization**: Tasks are grouped by user story to enable independent implementation
and testing of each story.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Initialize the solution, projects, package management, persistence, and
quality tooling.

- [X] T001 Create the solution and project folders under `src/` and `tests/` per
  `specs/001-technical-foundation/plan.md`
- [X] T002 Create the ASP.NET Core Web API project in `src/EventPass.Api/`
- [X] T003 Create the application project in `src/EventPass.Application/`
- [X] T004 Create the domain project in `src/EventPass.Domain/`
- [X] T005 Create the infrastructure project in `src/EventPass.Infrastructure/`
- [X] T006 Create the React 19, TypeScript, and Bootstrap frontend project in
  `src/EventPass.Web/`
- [X] T007 [P] Add project references for API, application, domain, and infrastructure
  boundaries in `src/`
- [X] T008 Create root `Directory.Packages.props` with centrally managed NuGet package
  versions and no per-project versions
- [X] T009 [P] Configure solution build settings to treat compiler and analyzer warnings
  as errors in the solution and project configuration
- [X] T010 Configure NuGet auditing in the solution and repository build scripts so
  Moderate, High, and Critical findings fail the build
- [X] T011 [P] Configure build, formatting, lint, type-check, and test scripts at
  repository root
- [X] T012 [P] Create API, application, domain, infrastructure, and frontend test project
  directories in `tests/`
- [X] T013 Configure SQL Server LocalDB on localhost and Windows Authentication using
  `ConnectionStrings/EventPassConnectionString` in
  `src/EventPass.Api/appsettings.Development.json`; verify
  no database connection string or secret is hardcoded in source code
- [X] T014 Remove the template WeatherForecast demo API controller and model from
  `src/EventPass.Api/Controllers/WeatherForecastController.cs` and
  `src/EventPass.Api/WeatherForecast.cs`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish shared architecture and durable persistence before user-story work.

**CRITICAL**: No user-story work can begin until this phase is complete.

- [ ] T014 Add centrally managed Entity Framework Core and SQL Server provider packages
  through `Directory.Packages.props` and package references in
  `src/EventPass.Infrastructure/EventPass.Infrastructure.csproj`
- [ ] T015 Configure Dependency Injection and application startup in
  `src/EventPass.Api/Program.cs`
- [ ] T016 Create the EF Core database context in
  `src/EventPass.Infrastructure/Persistence/EventPassDbContext.cs`
- [ ] T017 Add repository abstractions in
  `src/EventPass.Application/Abstractions/`
- [ ] T018 Add the SQL Server LocalDB repository implementation in
  `src/EventPass.Infrastructure/Repositories/`
- [ ] T019 [P] Create `Activity.Id`, `Activity.name`, and
  `Activity.fixedDisplayContent` as defined in
  `specs/001-technical-foundation/data-model.md` in `src/EventPass.Domain/`
- [ ] T020 [P] Create `Session.activityIdentity`, `Session.weekday`, `Session.startTime`,
  and `Session.capacityLimit` as defined in
  `specs/001-technical-foundation/data-model.md` in `src/EventPass.Domain/`
- [ ] T021 [P] Create `Registration.id`, `Registration.sessionIdentity`,
  `Registration.attendeeName`, `Registration.creationOrder`, and
  `Registration.concurrencyMetadata` as defined in
  `specs/001-technical-foundation/data-model.md` in `src/EventPass.Domain/`
- [ ] T022 Create EF Core mappings for `Activity.Id`, `Activity.name`,
  `Activity.fixedDisplayContent`, `Session.activityIdentity`, `Session.weekday`,
  `Session.startTime`, `Session.capacityLimit`, `Registration.id`,
  `Registration.sessionIdentity`, `Registration.attendeeName`,
  `Registration.creationOrder`, and `Registration.concurrencyMetadata` as defined in
  `specs/001-technical-foundation/data-model.md` in
  `src/EventPass.Infrastructure/Persistence/`
- [ ] T023 Create and apply the initial database migration in
  `src/EventPass.Infrastructure/Persistence/Migrations/`
- [ ] T024 Add fixed pilot initialization for 3 activities and 8 sessions without
  resetting existing registrations in
  `src/EventPass.Infrastructure/Persistence/`
- [ ] T025 Add health and readiness configuration in `src/EventPass.Api/`
- [ ] T026 Configure OpenAPI documentation in `src/EventPass.Api/Program.cs`
- [ ] T027 Verify the solution builds with zero compiler and analyzer warnings and fails
  on warnings in the solution build configuration

**Checkpoint**: Foundation infrastructure, persistence, CPM, auditing, and warning gates
are ready.

---

## Phase 3: User Story 1 - Start the Minimum Application Foundation (Priority: P1)

**Goal**: Provide runnable API and frontend entry points with no registration workflows.

**Independent Test**: Start both projects, confirm health and shell availability, and
confirm no create/edit/delete registration UI or endpoint exists.

### Tests for User Story 1

- [ ] T028 [P] [US1] Add contract tests for `/health` and `/api/catalogue` from
  `specs/001-technical-foundation/contracts/foundation.openapi.yaml` in
  `tests/EventPass.Api.IntegrationTests/`
- [ ] T029 [P] [US1] Add an integration test proving API startup and health in
  `tests/EventPass.Api.IntegrationTests/`
- [ ] T030 [P] [US1] Add a frontend shell test proving no registration mutation controls
  appear in `src/EventPass.Web/src/`

### Implementation for User Story 1

- [ ] T031 [US1] Implement API startup and health behavior in `src/EventPass.Api/`
- [ ] T032 [US1] Implement the fixed catalogue read endpoint in
  `src/EventPass.Api/Features/Catalogue/`
- [ ] T033 [US1] Implement catalogue application logic in
  `src/EventPass.Application/`
- [ ] T034 [US1] Create the frontend application shell and route host in
  `src/EventPass.Web/src/`
- [ ] T035 [US1] Ensure the frontend shell performs no business-rule or shared-data
  operations in `src/EventPass.Web/src/`

**Checkpoint**: User Story 1 is independently runnable and testable.

---

## Phase 4: User Story 2 - Prepare the Fixed Shared Domain (Priority: P2)

**Goal**: Persist exactly three activities and eight independent sessions with shared
registration state and empty fresh-pilot lists.

**Independent Test**: Fresh initialization returns 3 activities and 8 sessions with 0
registrations; normal restart preserves configured persistence; duplicate names remain separate.

### Tests for User Story 2

- [ ] T036 [P] [US2] Add domain tests for fixed Activity and independent Session
  identities in `tests/EventPass.Domain.UnitTests/`
- [ ] T037 [P] [US2] Add configured-persistence restart tests in
  `tests/EventPass.Infrastructure.IntegrationTests/`
- [ ] T038 [P] [US2] Add fresh-pilot initialization tests for 3 activities, 8 sessions,
  and empty registration lists in
  `tests/EventPass.Infrastructure.IntegrationTests/`
- [ ] T039 [P] [US2] Add duplicate-attendee-name independent-record tests in
  `tests/EventPass.Domain.UnitTests/`

### Implementation for User Story 2

- [ ] T040 [US2] Implement fixed Activity and Session seed data for the 2/4/2 session
  distribution in `src/EventPass.Infrastructure/Persistence/`
- [ ] T041 [US2] Implement Registration identity and capacity metadata in
  `src/EventPass.Domain/`
- [ ] T042 [US2] Implement repository methods that read shared state without user-specific
  copies in `src/EventPass.Infrastructure/Repositories/`
- [ ] T043 [US2] Implement normal-start initialization that never resets, archives,
  deletes, or rolls over state in
  `src/EventPass.Infrastructure/Persistence/`
- [ ] T044 [US2] Add data-integrity checks that occupancy is the registration count,
  never the count of unique names, in `src/EventPass.Domain/`
- [ ] T045 [US2] Ensure the configured database authentication contains no stored SQL
  credentials and keeps the connection string in application settings in
  `src/EventPass.Api/appsettings.Development.json` at
  `ConnectionStrings/EventPassConnectionString`

**Checkpoint**: User Story 2 persists the fixed shared domain independently.

---

## Phase 5: User Story 3 - Establish Safe Engineering Checks (Priority: P3)

**Goal**: Provide repeatable build, type-check, lint, test, NuGet audit, and contract
checks that meet the zero-warning gate.

**Independent Test**: Run all repository quality commands; each reports success or a
specific failure, and public contracts match implementation.

### Tests for User Story 3

- [ ] T046 [P] [US3] Add OpenAPI synchronization tests in
  `tests/EventPass.Api.IntegrationTests/`
- [ ] T047 [P] [US3] Add application unit tests for domain and service boundaries in
  `tests/EventPass.Application.UnitTests/`
- [ ] T048 [P] [US3] Add infrastructure integration tests for configured-persistence
  initialization and restart behavior in
  `tests/EventPass.Infrastructure.IntegrationTests/`

### Implementation for User Story 3

- [ ] T049 [US3] Add repeatable build and test scripts at repository root
- [ ] T050 [US3] Configure lint and formatting checks for API and frontend projects
- [ ] T051 [US3] Add frontend type-check and test commands in
  `src/EventPass.Web/package.json`
- [ ] T052 [US3] Add API contract generation and synchronization verification in
  `src/EventPass.Api/`
- [ ] T053 [US3] Add architecture checks preventing business logic and data access in
  `src/EventPass.Web/src/`
- [ ] T054 [US3] Add a repository security command that confirms NuGet audit findings
  are Low or None and fails on Moderate, High, or Critical findings

**Checkpoint**: All user stories are independently complete and verifiable.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Complete documentation and final quickstart validation.

- [ ] T055 [P] Document CPM, `Directory.Packages.props`, and NuGet audit usage in
  `specs/001-technical-foundation/quickstart.md`
- [ ] T056 Document configured-persistence setup and authentication prerequisites in
  `specs/001-technical-foundation/quickstart.md`
- [ ] T057 [P] Align the plan, data model, contracts, and tasks with the project
  constitution in `specs/001-technical-foundation/`
- [ ] T058 [P] Add no-reset, no-history, and no-user-identity checks to foundation tests
  in `tests/`
- [ ] T059 Run the complete Phase 0 quickstart in
  `specs/001-technical-foundation/quickstart.md`
- [ ] T060 Verify no required task implements registration creation, editing, deletion,
  refresh, or catalogue mutation outside Phase 0
- [ ] T061 [P] Run final solution build and confirm zero warnings and Low-or-None NuGet
  security audit results
- [ ] T062 [P] Scan source, project files, migrations, tests, and documentation examples
  for hardcoded database connection strings or secrets; verify all resolved values come
  from application settings or development/host secret configuration and that the
  database value is read from `ConnectionStrings/EventPassConnectionString`

---

## Dependencies & Execution Order

- **Phase 1**: No dependencies.
- **Phase 2**: Depends on Phase 1 and blocks all user stories.
- **Phase 3 US1**: Depends on Phase 2; independent of US2 and US3.
- **Phase 4 US2**: Depends on Phase 2; independent of US1 and US3.
- **Phase 5 US3**: Depends on Phase 2; verifies the shared foundation.
- **Phase 6**: Depends on all selected user-story phases.

## Parallel Opportunities

- T007-T009 and T011-T012 can run in parallel after project structure exists.
- T019-T021 domain entities can run in parallel.
- T028-T030 US1 tests can run in parallel.
- T036-T039 US2 tests can run in parallel.
- T046-T048 US3 tests can run in parallel.
- T055, T057-T058, T061-T062 are parallelizable polish checks where dependencies allow.
- T056 follows T055 because both update `quickstart.md`.

## Implementation Strategy

### MVP First

1. Complete Setup and Foundational phases.
2. Complete US1 and verify the runnable API shell and frontend shell.
3. Stop and validate US1 before implementing later stories.

### Incremental Delivery

1. Add US2 and verify fixed shared persistence.
2. Add US3 and verify repeatable quality, audit, and zero-warning checks.
3. Complete polish and quickstart validation.

## Notes

- [P] tasks are parallelizable only when they do not depend on incomplete tasks.
- [US1], [US2], and [US3] map tasks to specification user stories.
- Every task includes an exact file or directory path.
