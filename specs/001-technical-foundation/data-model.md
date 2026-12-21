# Phase 0 Data Model

## Activity

- **Key:** Stable activity identity, fixed to Yoga, English, or Tech Q&A.
- **Fields:** Id, name, fixed display content.
- **Relationships:** Has exactly the fixed sessions assigned to it.
- **Rules:** Activities are fixed; Phase 0 provides no create/update/delete operations.

## Session

- **Key:** Stable unique identity derived from activity, weekday, and start time.
- **Fields:** Id, activity identity, weekday, start time, and capacity limit.
- **Relationships:** Belongs to one activity and owns zero or more registrations.
- **Rules:** Three activity groups contain 2, 4, and 2 sessions respectively. Capacity
  is 10 for all sessions. The data model does not apply past or closed states.

## Registration

- **Key:** Independent registration identity.
- **Fields:** Id, session identity, attendee name field for later operations, creation
  order metadata, and internal concurrency metadata needed for later safe updates.
- **Relationships:** Belongs to exactly one session.
- **Rules:** Each record counts as exactly one occupied place. Duplicate-looking names
  do not merge records. Phase 0 stores no user identity or change history.

## Shared Booking State

- **Definition:** The current registration collection associated with the fixed sessions.
- **Storage:** SQL Server LocalDB on localhost, accessed with Windows Authentication
  through Entity Framework Core and the repository pattern.
- **Rules:** State is shared across users and is persisted outside user-specific copies.
  Normal component restarts preserve it. Initialization must not reset, archive, delete,
  or roll it over automatically.

## Identity and Uniqueness

- Activity names and session combinations are fixed and unique.
- A registration is unique by its own identity, not by attendee name.
- Session occupancy is measured by counting registration records, never by unique name.
