<!--
Sync Impact Report:
- Version change: 1.0.1 -> 1.0.2
- Modified principles: none (initial governed constitution)
- Added principles: API-First Architecture; Presentation-Only Frontend; Code Quality;
  Documented APIs; Testing; Accessible Experiences
- Added sections: Technology Stack; Development Standards
- Removed sections: none
- Modified constraints: Removed implementation-specific database hosting details;
  the implementation plan carries project-specific infrastructure decisions.
- Follow-up TODOs: none.
-->

# EventPass Constitution

## Core Principles

### I. API-First Architecture

All business logic MUST reside in the ASP.NET Core Web API, which is authoritative for
business rules and data access. Every feature MUST expose the API contract that governs
its behavior so clients remain consistent and replaceable.

### II. Presentation-Only Frontend

The React frontend MUST contain only presentation and client-side workflow logic.
It MUST NOT duplicate business rules or authoritative data access.

### III. Code Quality

Code MUST follow SOLID, Clean Code, and Clean Architecture principles. Responsibilities
MUST be separated, dependencies explicit, and implementations simple, readable,
maintainable, and testable.

### IV. Documented APIs

Every public API MUST be documented with OpenAPI/Swagger. API documentation MUST remain
synchronized with implementation, including request, response, and error contracts.

### V. Testing

Deliverables MUST include appropriate unit and integration tests and critical-workflow
end-to-end tests. Bug fixes MUST include regression tests that demonstrate the defect
is prevented.

### VI. Accessible Experiences

User experiences MUST be responsive and conform to WCAG 2.2 Level AA, the HTML Living
Standard, and CSS Web Standards. Accessibility MUST be verified with automated checks
and manual keyboard and assistive-technology testing.

## Technology Stack

- Frontend: React 19, TypeScript, and Bootstrap.
- Backend: ASP.NET Core Web API on .NET 10.
- Persistence: Repository pattern and Entity Framework Core, with the persistence
  engine selected in the implementation plan.

## Development Standards

- Organize features within feature-based folders and established architectural boundaries.
- Use Dependency Injection for service dependencies.
- Use async APIs and I/O for non-blocking operations.
- Pass builds, type checks, linting, and relevant tests before merge.
- Review code for quality, testing, accessibility, and architectural compliance.

## Governance

This constitution supersedes conflicting project conventions. Amendments MUST be
documented, approved, and accompanied by a migration plan when existing work is affected.
Every pull request and review MUST verify compliance with these principles. Exceptions
MUST be explicit, justified, and recorded in the relevant amendment or implementation
plan.

The constitution MUST be amended with semantic versioning:

- MAJOR for incompatible governance or principle removals or redefinitions.
- MINOR for new or materially expanded principles or sections.
- PATCH for clarifications, wording, or non-semantic refinements.

**Version**: 1.0.2 | **Ratified**: 2026-12-21 | **Last Amended**: 2026-12-21
