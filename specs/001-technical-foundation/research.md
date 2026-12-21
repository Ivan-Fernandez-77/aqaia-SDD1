# Phase 0 Research

## Decision: ASP.NET Core Web API foundation

- **Decision:** Use ASP.NET Core Web API on .NET 10.
- **Rationale:** It is required by the project constitution and provides the authoritative
  API boundary for fixed catalogue data and later business operations.
- **Alternatives considered:** Single monolith UI-hosted logic and separate unstructured
  services; both conflict with the API-first and architectural-boundary constitution.

## Decision: React, TypeScript, and Bootstrap frontend shell

- **Decision:** Use React 19, TypeScript, and Bootstrap.
- **Rationale:** This stack is required by the project constitution. Phase 0 adds only
  the runnable shell and no completed catalogue or booking behavior.
- **Alternatives considered:** Adding prototype workflow components now or creating the
  frontend as an independent standalone app; neither is part of minimum Phase 0 scope.

## Decision: SQL Server LocalDB with Entity Framework Core

- **Decision:** Use SQL Server LocalDB on localhost for persistence, Windows
  Authentication for database access, Entity Framework Core for data access, and the
  repository pattern for explicit boundaries.
- **Rationale:** It matches the constitution and gives later phases durable shared state.
- **Alternatives considered:** Browser or file persistence; both would violate the
  authoritative shared-state direction and normal restart durability requirements.

## Decision: Fixed domain initialization

- **Decision:** Seed exactly 3 activities and 8 sessions only when pilot data is
  first prepared. Normal application startup must not reset or modify registration state.
- **Rationale:** It satisfies FR-004, FR-005, FR-006A-006D, FR-029, and FR-042A-042B
  without inventing an automatic lifecycle outside the approved requirements.
- **Alternatives considered:** Automatic seed on every startup or automatic rollover;
  both would violate preservation and no-reset requirements.

## Decision: Minimal Phase 0 API surface

- **Decision:** Expose health/readiness and fixed-catalogue read contracts only. Do not
  expose registration create, update, or delete operations.
- **Rationale:** The roadmap limits Phase 0 to scaffolding and a fixed shared domain.
  Read contracts provide a verifiable foundation for Phase 1.
- **Alternatives considered:** Implementing the first booking slice or a full read API;
  these belong to later vertical phases.

## Decision: Foundation quality gates

- **Decision:** Require build, type-check, lint, unit, integration, and contract checks
  in repeatable repository commands.
- **Rationale:** It matches the constitution and establishes a merge-quality baseline.
- **Alternatives considered:** Deferring tests to Phase 4; explicitly prohibited by the
  roadmap and constitution.

## Decision: NuGet package security audit

- **Decision:** Configure NuGet auditing as a merge-quality gate and require every
  finding to have Low or None severity.
- **Rationale:** This is a stricter, explicit Phase 0 dependency-security requirement.
  Moderate, High, or Critical package vulnerabilities block approval.
- **Alternatives considered:** Permitting moderate or higher findings with later
  remediation; these are incompatible with the requested security threshold.

## Decision: Zero-warning compilation

- **Decision:** Configure the solution and repository build scripts to treat compiler
  and analyzer warnings as errors, requiring a warning-free build.
- **Rationale:** This makes warning-free compilation an explicit merge and acceptance gate.
- **Alternatives considered:** Allowing warnings with a backlog or ignoring selected
  warnings; neither satisfies the requested zero-warning requirement.

## Decision: Externalized database and secret configuration

- **Decision:** Keep database connection strings and all secrets outside source code
  and project files, using application settings plus development/host secret
  configuration.
- **Rationale:** This prevents credentials and environment-specific connection details
  from being committed or embedded while preserving Windows Authentication for LocalDB.
- **Alternatives considered:** Hardcoded environment-specific values or checked-in
  secrets; both are rejected.
