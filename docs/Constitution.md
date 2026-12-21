/speckit.constitution

Create a concise EventPass constitution in English defining high-level
principles for code quality, testing, and accessible user experiences.

Use these documents as references, without repeating their requirements:
- docs/requirements/EventPass_Requirements_v1.4.md
- docs/requirements/eventpass-bootstrap-prototype.html

The requirements define functional scope and prevail over the prototype.
The prototype provides the content and visual reference.

Include six core principles:
1. API-first architecture: all business logic resides in the ASP.NET Core
   Web API, which is authoritative for business rules and data access.
2. Presentation-only frontend: React contains only presentation and
   client-side workflow logic, without duplicating business logic.
3. Code quality: follow SOLID, Clean Code, and Clean Architecture; keep
   responsibilities separated, dependencies explicit, and code simple,
   readable, maintainable, and testable.
4. Documented APIs: document all public APIs with OpenAPI/Swagger and
   keep documentation synchronized with implementation.
5. Testing: require appropriate unit, integration, and critical-workflow
   end-to-end tests, plus regression tests for bug fixes.
6. Accessible experiences: require responsive design, WCAG 2.2 Level AA,
   HTML Living Standard, and CSS Web Standards, validated with automated
   checks and manual keyboard and assistive-technology testing.

Technology stack:
- Frontend: React 19, TypeScript, Bootstrap.
- Backend: ASP.NET Core Web API (.NET 10).
- Persistence: Repository pattern, Entity Framework Core, SQL Server LocalDB
  on localhost, with Windows Authentication.

Development standards:
- Feature-based folder structure within architectural boundaries.
- Dependency Injection throughout service dependencies.
- Async-first APIs and I/O.
- Passing builds, type checks, linting, and relevant tests before merge.
- Code reviews checking quality, testing, accessibility, and architecture.

Keep the result at this prompt's level of detail: approximately 60–75
Markdown lines, with one short paragraph per principle and compact lists.
Use clear MUST statements. Do not add implementation strategies,
specific business rules, detailed test scenarios, performance thresholds,
or additional policies. Modify only the constitution.