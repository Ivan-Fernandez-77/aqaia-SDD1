# EventPass Implementation Roadmap

## Purpose

This roadmap decomposes the approved requirements into vertical delivery phases. It follows
the requirements where they conflict with the prototype and uses the prototype only for
fixed content and UI reference.

## Proposed Delivery Phases

### Phase 0: Project and Technical Foundation

**Objective:** Establish the minimum ASP.NET Core, React, SQL Server LocalDB on
localhost with Windows Authentication, test, and development foundation needed by
later vertical slices.

**User/business value:** Provides a deployable technical baseline and a shared domain
model for the fixed catalogue and registration data.

**Requirements:** FR-004, FR-005, FR-006A-006D, FR-016B, FR-017, FR-029,
FR-031A-031C, FR-042A-042B, NFR-008, NFR-010-013, SEC-004-005, SEC-007.

**Prototype included:** Project shell, routing host, and representative catalogue/data
models only; no completed business workflow.

**Explicitly out of scope:** Catalogue mutation, create/edit/delete workflows, refresh
policies, and release hardening.

**Dependencies:** None.

**Deliverables:** Working frontend and API projects; fixed activity/session seed model;
persistent shared registration store; data migrations or equivalent initialization;
OpenAPI baseline; unit/integration test infrastructure; CI build and lint foundations.

**Acceptance criteria:** The application builds and starts locally; all eight sessions
are represented as independent records; initial lists start empty when pilot data is
prepared; data survives normal process restarts; API and UI may be started independently.

**Spec Kit suitability:** One feature cycle, split further only if infrastructure and
domain setup are too large for one implementation cycle.

### Phase 1: Read-Only Catalogue and Activity Detail Shell

**Objective:** Deliver the complete read-only weekly catalogue and fixed activity detail
views using real shared state.

**User/business value:** Users can discover all activities and sessions and consult
current availability and shared registration lists.

**Requirements:** FR-001-002, FR-003A-003D, FR-007A-008, FR-009A-009E,
FR-010A-010E, FR-018, FR-022A-022B, FR-023A-023B, FR-028, FR-030A-030B,
FR-030F-030H, FR-036-037B, FR-039D, FR-040-041B, NFR-001-006, NFR-007, NFR-009,
NFR-014-015, SEC-001-003, SEC-006, SEC-008-010.

**Prototype included:** Activities home; Yoga, English, and Tech Q&A fixed content;
activity cards and session rows; detail routing; detail panels, empty states, availability,
capacity indicators, Refresh, and Activity not found.

**Explicitly out of scope:** Registration creation, editing, and deletion; conflict
editing; one-place concurrency behavior beyond read-only capacity display.

**Dependencies:** Phase 0.

**Deliverables:** Responsive home and detail screens; fixed navigation; shared read APIs;
manual and scheduled refresh behavior; loading/error/refresh states; route handling;
keyboard and assistive-technology baseline.

**Acceptance criteria:** Exactly three activities and eight sessions appear in the required
order; availability uses the required text; detail lists show names and creation order;
unknown routes show Activity not found; initial and refresh failures retain or omit data
according to FR-037A-037B; responsive and keyboard checks pass.

**Spec Kit suitability:** Split into a catalogue feature and a detail/refresh feature if
independent acceptance cycles reduce implementation risk.

### Phase 2: Create Registration

**Objective:** Deliver one complete booking flow for one selected session.

**User/business value:** Users can add themselves or another person to a session and
receive clear success, validation, and capacity feedback.

**Requirements:** FR-011A-015, FR-016A, FR-019A, FR-020-021C, FR-030C,
FR-035A, FR-035C, FR-039A.

**Prototype included:** Booking dialog, attendee-name field, context, full-session
state, validation text, Cancel/Close/Escape behavior, disabled pending submit, toast
feedback, and modal focus behavior.

**Explicitly out of scope:** Editing or deleting registrations and post-edit conflict
resolution.

**Dependencies:** Phases 0 and 1.

**Deliverables:** Create API and UI flow; atomic capacity enforcement; duplicate-name
support; trimmed and validated name handling; pending, retry, full, validation, and
technical error states.

**Acceptance criteria:** Valid names create exactly one independent record; duplicate names
remain independent; capacity cannot exceed 10; simultaneous final-place requests accept
only one; dialog focus and focus restoration work; name and session feedback is accurate.

**Spec Kit suitability:** One feature cycle; it is a coherent end-to-end functional slice.

### Phase 3: Edit and Delete Registrations

**Objective:** Deliver safe inline editing and immediate deletion of shared registrations.

**User/business value:** Users can correct a registration or remove it from a session
without leaving the activity detail context.

**Requirements:** FR-019B-019C, FR-024-027, FR-030D-030E, FR-030I,
FR-032A-032D, FR-033A-033B, FR-034A-034B, FR-035B, FR-039B-039C.

**Prototype included:** Inline editor, Save/Cancel actions, edit and delete icons,
conflict and removed-state handling, pending deletion, retry feedback, and success toast.

**Explicitly out of scope:** Registration restoration, change history, and activity
administration.

**Dependencies:** Phases 0-2.

**Deliverables:** Update/delete APIs and UI; optimistic-concurrency or equivalent
conflict detection; preserved edit drafts and focus; removed-registration handling;
pending, retry, conflict, and success states.

**Acceptance criteria:** Update affects only the selected record and preserves session
and position; deletion removes only the selected record; conflicts do not overwrite
newer values; navigation/cancel discard drafts; concurrent deletions report removal
accurately; no partial operation is reported as success.

**Spec Kit suitability:** Split into editing and deletion features only if conflict
handling makes the combined cycle impractical.

### Phase 4: Cross-Functional Hardening and Release Readiness

**Objective:** Validate the complete application against security, accessibility,
performance, compatibility, availability, and data-integrity requirements.

**User/business value:** The delivered application is safe, usable, supportable, and
ready for the pilot acceptance environment.

**Requirements:** NFR-001-017 and SEC-001-010 remain verification requirements;
FR-035C and all FR-039E error text remain integration acceptance; FR-042A-042B
remain persistence acceptance.

**Prototype included:** Full visual review against the approved prototype; all
screens, states, dialogs, and feedback messages.

**Explicitly out of scope:** New business features and integrations listed in Section 9
of the requirements.

**Dependencies:** Phases 0-3.

**Deliverables:** End-to-end and regression suites; concurrency and persistence tests;
WCAG 2.2 AA checks; keyboard and assistive-technology reports; responsive and zoom checks;
Chrome/OS/version evidence; performance evidence for 20 concurrent users; deployment,
seed, maintenance, backup, and rollback documentation.

**Acceptance criteria:** The acceptance environment passes all relevant functional and
cross-cutting requirements; 95th-percentile operations meet 2 seconds; 360/768/1440 pixel
layouts and 200% zoom work; Chrome acceptance evidence is recorded; no capacity, partial
success, or stale-success defect remains.

**Spec Kit suitability:** One final feature cycle for acceptance test implementation,
with separate cycles for infrastructure or deployment work where needed.

## Implementation Order and Rationale

1. **Phase 0:** Establish persistence and the fixed domain model before implementing UI
   workflows.
2. **Phase 1:** Deliver real read-only navigation and state before mutation workflows.
3. **Phase 2:** Add the first end-to-end value: a complete booking slice.
4. **Phase 3:** Complete registration maintenance by adding safe updates and deletion.
5. **Phase 4:** Verify every screen and operation together for cross-cutting release gates.

This order minimizes frontend-only and backend-only work, and keeps each functional slice
independent of the remaining mutation workflows.

## Requirement-to-Phase Traceability

### Functional Requirements

| Phase | Requirement IDs |
|---|---|
| Phase 0 | FR-004, FR-005, FR-006A-006D, FR-016B, FR-017, FR-029, FR-031A-031C, FR-042A-042B |
| Phase 1 | FR-001-002, FR-003A-003D, FR-007A-008, FR-009A-009E, FR-010A-010E, FR-018, FR-022A-022B, FR-023A-023B, FR-028, FR-030A-030B, FR-030F-030H, FR-036-037B, FR-039D, FR-040-041B |
| Phase 2 | FR-011A-015, FR-016A, FR-019A, FR-020-021C, FR-030C, FR-035A, FR-035C, FR-039A |
| Phase 3 | FR-019B-019C, FR-024-027, FR-030D-030E, FR-030I, FR-032A-032D, FR-033A-033B, FR-034A-034B, FR-035B, FR-039B-039C |
| Cross-cutting | FR-038A-038C, FR-039E, FR-042A-042B (shared behavior verified throughout all phases) |

### Non-Functional Requirements

| Phase | Requirement IDs |
|---|---|
| Phase 0 | NFR-008, NFR-010-013 |
| Phase 1 | NFR-001-007, NFR-009, NFR-014-015 |
| Phase 2 | NFR-003-005, NFR-007-011 |
| Phase 3 | NFR-003-005, NFR-007, NFR-010-013 |
| Phase 4 | NFR-001-017 |

### Security Requirements

| Phase | Requirement IDs |
|---|---|
| Phase 0 | SEC-004-005, SEC-007 |
| Phase 1 | SEC-001-003, SEC-006, SEC-008-010 |
| Phase 2 | SEC-007-008 |
| Phase 3 | SEC-007-008 |
| Phase 4 | SEC-001-010 |

## Traceability Verification

- Every explicit FR, NFR, and SEC requirement is represented in the matrix.
- Requirements assigned to a vertical phase are its primary delivery owner.
- Cross-cutting requirements also appear as release-verification criteria in Phase 4; they
  are not duplicated as new business behavior.
- Phase 4 is the acceptance owner for NFR-001-017 and SEC-001-010.
- Requirements in Section 9, "Out of scope," are deliberately absent from the roadmap.

## Unresolved Decisions and Conflicts

1. The exact acceptance environment, hosting configuration, and performance-test data set
   are not specified. Phase 4 requires owner confirmation.
2. Customer IT policies for transmission protection and infrastructure controls are
   unresolved; SEC-009 and the custody of ENS/GDPR/ISO applicability require confirmation.
3. The approved requirements do not define the exact character allowlist beyond rejecting
   line breaks, tabs, control characters, and presentation-breaking content. The
   implementation must not invent a stricter business rule.
4. Pilot data preparation, initial empty state responsibility, and planned maintenance
   windows are outside the application and require an operational decision.
5. The project uses SQL Server LocalDB on localhost with Windows Authentication;
   no browser, file, or service-account persistence is approved for this implementation.
6. NFR-016-017 describe continuous pilot availability without an operating schedule;
   planned-maintenance and outside-control definitions require customer confirmation.

