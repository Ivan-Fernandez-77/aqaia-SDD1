Analyze the complete application requirements and the UI prototype before starting implementation.

Authoritative inputs:

- Requirements: docs/requirements/[REQUIREMENTS_FILE].md

- UI prototype: [PROTOTYPE_PATH]

- Project constitution: .specify/memory/constitution.md

Create a proposed implementation roadmap that divides the application into small, spec kit suitable, coherent and testable delivery phases. 

Use this initial structure as a starting hypothesis, but revise it if the requirements show that another decomposition is more coherent:

- Phase 0: Project scaffolding and technical foundation
- Phase 1: Read-only application shell and UI
- Phase 2: First end-to-end functional slice
- Phase 3 and subsequent phases: Remaining functional capabilities
- Final phase: Cross-functional hardening, validation and release readiness

For each phase, define:

1. Phase name and objective.
2. User or business value delivered.
3. Requirements included, referencing their identifiers.
4. Prototype screens, states and interactions included.
5. Explicitly out-of-scope requirements.
6. Dependencies on previous phases.
7. Expected deliverables.
8. Acceptance criteria.
9. Whether the phase is suitable for one Spec Kit feature cycle or should be divided further.
10. Proposed implementation order and rationale.

Apply these decomposition rules:

- Prefer vertical, end-to-end functional slices over frontend-only or backend-only layers.
- Phase 0 may contain only the minimum scaffolding required by later phases.
- Phase 1 may create the read-only UI shell, navigation, layouts and representative states, but must not simulate completed business functionality.
- Do not duplicate requirements across phases.
- Do not omit any approved requirement.
- Keep security, accessibility, testing and validation applicable within every phase instead of postponing all quality work until the end.
- Treat the prototype as a UI and interaction reference, not as a source of new business requirements.
- Flag conflicts, missing decisions or requirements that cannot be assigned confidently.
- Do not invent business rules.
- Do not generate spec.md, plan.md or tasks.md yet.
- Do not implement or modify application code.

Create a requirement-to-phase traceability matrix and verify that every approved requirement is assigned exactly once, except explicitly identified cross-cutting requirements.

Save the proposed roadmap as:

docs/implementation-plan.md

Stop after creating the document. Summarize the proposed phases, unresolved decisions and traceability gaps.