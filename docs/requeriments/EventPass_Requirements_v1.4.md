# EventPass

**Software Requirements Specification**  
*Activity booking application*

| **Field** | **Value** |
|---|---|
| **Client** | Internal |
| **Project** | EventPass |
| **Document** | Requirements specification |
| **File name** | EventPass_Requirements_v1.4.md |
| **Version** | 1.4 |
| **Date** | 16 October 2026 |

# Document version control

| **DATE** | **VERSION** | **AUTHOR** | **DESCRIPTION** |
|---|---:|---|---|
| 16/10/2026 | 1.0 | Aqaia Consulting | Initial requirements document based on the provided EventPass definition and interactive pilot. |
| 16/10/2026 | 1.1 | Aqaia Consulting | Requirements updated following gap analysis and business-rule clarification. |
| 16/10/2026 | 1.2 | Aqaia Consulting | Functional requirements converted to atomic EARS syntax without changing the agreed scope. |
| 16/10/2026 | 1.3 | Aqaia Consulting | Clean implementation baseline containing only the definitive EARS functional requirements. |
| 16/10/2026 | 1.4 | Aqaia Consulting | Requirements reconciled with the approved prototype and initial baseline while preserving the simplified pilot scope. |

# Contents

1. Introduction  
   1.1 Business needs  
   1.2 Proposed solution  
   1.3 Regulations compliance  
   1.4 Requirements and prototype precedence  
2. Application context  
   2.1 Product overview and users  
   2.2 Application screens  
   2.3 Acronyms and abbreviations  
3. Functional requirements  
4. External interface requirements  
5. Integrations  
6. Non-functional requirements  
7. Software / hardware  
8. Security requirements  
9. Out of scope

# 1. Introduction

This document defines the requirements for EventPass, a web application for viewing activities and managing shared session booking lists from desktop and mobile devices. It is based on the business definition supplied for the project and on the interactive pilot.

This document is the working scope baseline for the application implementation. Any functionality not explicitly included is out of scope unless incorporated through the agreed change-control process.

## 1.1 Business needs

- Provide one simple place where activities and their weekly sessions can be consulted.
- Replace informal or fragmented registration lists with a shared and current list for each session.
- Allow users to add, update, or remove registrations without an administration workflow.
- Make the service usable from both computers and mobile devices.
- Keep the application intentionally simple by using fixed activities, schedules, and descriptive information.

## 1.2 Proposed solution

EventPass will provide an English-only responsive web interface with a fixed weekly catalogue of three activities: Yoga, English, and Tech Q&A.

For the purposes of the pilot, the application represents a single fixed week without calendar dates. Each displayed activity, weekday, and start time represents an independent session with a maximum capacity of 10 registrations.

The registration lists shall start empty at the beginning of the pilot and shall remain available throughout the pilot. EventPass shall not reset, archive, remove, or roll over registrations automatically. Initial preparation and final removal of the pilot data shall take place outside EventPass under the responsibility of the customer-designated team.

Any user accessing the application may view the catalogue and shared registration lists and may create, edit, or delete a registration for themselves or another person. All schedules will be displayed in 24-hour format and interpreted in the Europe/Madrid time zone. The displayed time will remain fixed and will not be converted to the viewer's device or geographic time zone.

## 1.3 Regulations compliance

The implementation shall comply with applicable Spanish and European legislation and with the hosting organisation's internal policies. The definitive applicability of GDPR, ENS, ISO/IEC 27001:2022, and ISO 9001 controls shall be confirmed by the customer according to the personal data stored and the organisation's security classification.

## 1.4 Requirements and prototype precedence

The approved requirements document shall prevail if it conflicts with the reference prototype.

The reference prototype is `eventpass-bootstrap-prototype.html`. It shall be used as the approved source for the fixed activity content and as the visual reference for the information hierarchy, navigation, activity cards, session panels, booking dialog, inline editing, capacity states, and feedback messages.

No behaviour visible only in the reference prototype shall be considered a requirement unless it is explicitly included in this document.

# 2. Application context

## 2.1 Product overview and users

EventPass is a self-service application available within the corporate intranet. Any person who has legitimately accessed the corporate intranet from which EventPass is published may use the application.

EventPass does not require users to register, sign in, or authenticate within the application. EventPass shall not apply additional identity, group, role, or permission controls.

All users accessing EventPass have the same functional permissions and can view and manage any registration. Registrations are not owned by individual users. No activity-administration functionality is included.

A user may register another person by entering that person's name. The user making the registration is responsible for having that person's knowledge or authorisation. EventPass shall not request or store evidence of that authorisation and shall not notify the registered person.

| **Activity** | **Sessions** | **Capacity per session** |
|---|---|---:|
| Yoga | Monday 08:00; Monday 18:00 | 10 |
| English | Tuesday 08:30; Tuesday 18:00; Thursday 08:30; Thursday 18:00 | 10 |
| Tech Q&A | Wednesday 13:00; Wednesday 15:00 | 10 |

For the purposes of the pilot, EventPass represents a single fixed week without calendar dates. Each activity, weekday, and start-time combination represents an independent session with its own registration list and a maximum capacity of 10 registrations. The pilot does not manage different calendar weeks or dates.

Each registration is an independent record, even when its attendee name, activity, weekday, and start time are identical to another registration. Editing or deleting a registration shall affect only the row selected by the user.

## 2.2 Application screens

### 2.2.1 Activities screen (home)

**Purpose:** Provide the entry point to the application and a complete weekly overview.

- A header displays the EventPass brand, access to Activities, and the Europe/Madrid time-zone label.
- The main area displays the activities in this order: Yoga, English, and Tech Q&A.
- Each activity card shows the fixed content included in the reference prototype `eventpass-bootstrap-prototype.html`.
- Each card lists all sessions for that activity, ordered by weekday from Monday to Friday and then by ascending start time.
- Each listed session shows its weekday, start time, availability, and Book action.
- Availability is displayed as “N spots left” when between 2 and 10 places remain, “1 spot left” when one place remains, and “Full · 10/10” when no places remain.
- A session with 10 registrations is visibly marked as Full and its Book action remains visible but disabled.
- The Activities screen does not display attendee names or Edit and Delete actions.
- No specific visual highlight for the last available place is required.
- Selecting View activity opens the corresponding Activity detail screen.
- A Refresh action reloads the shared availability and registration data.
- The layout changes to a single-column presentation on narrow mobile screens without removing functionality.

### 2.2.2 Activity detail screen

**Purpose:** Present the complete fixed information for one activity and allow the user to manage the shared lists for all its sessions.

- A back link returns to the Activities screen.
- The screen displays the fixed content for the selected activity exactly as included in the reference prototype `eventpass-bootstrap-prototype.html`.
- The duration is informative. EventPass shall not calculate or display a session end time.
- A Choose your session section displays a separate panel for every weekday and start-time combination.
- Session panels are ordered by weekday from Monday to Friday and then by ascending start time.
- Each session panel shows the weekday, start time, availability, a visual capacity indicator, the Book action, and the complete shared registration list.
- Availability is displayed as “N spots left” when between 2 and 10 places remain, “1 spot left” when one place remains, and “Full · 10/10” when no places remain.
- When a session contains 10 registrations, the session is marked as Full and its Book action remains visible but disabled.
- Registrations are displayed in creation order, with the oldest registration first.
- Editing a registration does not change its position in the list.
- Each registration row shows the attendee name and actions to edit or delete that registration. Edit and Delete actions are available only in the Activity detail screen.
- If a list is empty, an empty-state message from the reference prototype `eventpass-bootstrap-prototype.html` invites the user to create the first registration.
- The screen uses only the user-facing text included in the reference prototype `eventpass-bootstrap-prototype.html` and the messages explicitly required by this document.

### 2.2.3 Book a session dialog

**Purpose:** Add a registration to a selected session without leaving the current context.

- The dialog identifies the activity, weekday, start time, and Madrid time context. The selected session cannot be changed from the dialog.
- The user enters the attendee name. The same form is used whether booking for themselves or another person.
- The application removes spaces at the beginning and end of the entered value.
- After trimming, the attendee name is mandatory and may contain no more than 100 characters.
- The name may contain international letters, internal spaces, apostrophes, and hyphens.
- The name shall not contain line breaks, tabs, control characters, or content capable of altering the intended behaviour or presentation of the application.
- EventPass shall preserve the entered capitalisation, accents, and internal spaces.
- Book session submits the request.
- From the first submission until a response is received, the submission action is disabled. One confirmed interaction may create no more than one registration.
- Cancel, Close, clicking outside the dialog, or pressing Escape closes the dialog without saving and discards the entered value. No additional confirmation is displayed.
- Keyboard focus remains inside the open dialog and returns to the initiating control after closure.
- If the session becomes full before submission completes, the registration is rejected, no registration is created, and the dialog shows that the session is full. The current session state is then displayed.
- Duplicate attendee names are permitted and are not blocked or warned about.

### 2.2.4 Inline registration editor

**Purpose:** Change the attendee name directly within the selected session list.

- Selecting Edit replaces the selected registration row with a name field and Save and Cancel actions.
- The same trimming, mandatory-field, allowed-content, and maximum-length rules used for creation apply to editing.
- Save submits the change. From the first submission until a response is received, Save is disabled. One confirmed interaction may apply no more than one modification.
- Cancel discards the local edit immediately.
- Editing a name does not change session occupancy or the registration's position in the list.
- If the registration changed after the user started editing, EventPass shall not save or overwrite the newer value. It shall retain the user's draft temporarily, display the current stored name, and provide Load current value and Cancel actions.
- Load current value replaces the draft with the current stored value. The user must then edit and save the value again if a further change is required.
- If the registration has already been removed, the editor closes without saving, the user is informed that the registration no longer exists, and the list is refreshed. The draft is not retained.
- Automatic or manual refresh does not discard an unsaved edit draft.
- Cancel, Back, or navigation away from the screen discards an unsaved edit draft without requesting confirmation.

### 2.2.5 Delete and feedback states

- Selecting Delete starts deletion without requesting confirmation.
- The registration remains visible while deletion is pending, and incompatible actions for that registration are disabled.
- After successful deletion, the registration is removed and the application displays “Booking removed.”
- If deletion fails, the registration remains visible, an error is shown, and a Retry action is provided.
- A deleted registration cannot be restored from EventPass.
- If two users attempt to delete the same registration, the first successful operation removes it. The second user is informed that the registration no longer exists, and the list is refreshed.
- Successful creation feedback identifies the attendee name, activity, weekday, and start time.
- Successful update feedback identifies the updated attendee name, activity, weekday, and start time.
- Successful deletion feedback identifies the deleted attendee name, activity, weekday, and start time.
- Successful refresh feedback confirms that the displayed information has been updated.
- If initial loading fails, EventPass displays an error and a Retry action instead of an empty activity or registration list.
- If refresh fails while data is already displayed, EventPass retains the displayed data, indicates that it may be out of date, and provides a Retry action.
- Successful creation, update, deletion, and refresh operations are confirmed through visible and assistive-technology-compatible non-blocking feedback.
- Validation errors preserve the entered name so that the user can correct it.
- Capacity errors preserve the entered name while the error remains visible, but resubmission is not permitted until the current session state has been retrieved.
- Technical or connectivity errors preserve the entered name and provide an explicit retry action.
- No error closes the booking dialog or editor unless the edited registration has been deleted.
- Application or connectivity failures are presented in plain English and do not falsely indicate that a change was saved.
- An unknown activity or malformed activity route displays an Activity not found message and one action to return to Activities. EventPass does not attempt to interpret or correct the route automatically.

## 2.3 Acronyms and abbreviations

| **TERM** | **MEANING** |
|---|---|
| GDPR | General Data Protection Regulation |
| ENS | Esquema Nacional de Seguridad |
| UI | User Interface |
| WCAG | Web Content Accessibility Guidelines |

# 3. Functional requirements

**FR-001** The EventPass system shall display exactly three activities in the following order: Yoga, English, and Tech Q&A.

**FR-002** The EventPass system shall display the eight sessions and start times defined in section 2.1.

**FR-003A** The EventPass system shall display one fixed week without calendar dates.

**FR-003B** The EventPass system shall provide no navigation to another week.

**FR-003C** The EventPass system shall allow registration operations for every session regardless of whether its displayed weekday and start time have passed.

**FR-003D** The EventPass system shall not apply a Past or Closed state to a session.

**FR-004** The EventPass system shall treat each unique combination of activity, weekday, and start time as an independent session with its own registration list.

**FR-005** Before the EventPass pilot starts, each of the eight session registration lists shall contain zero registrations.

**FR-006A** The EventPass system shall not automatically reset registrations.

**FR-006B** The EventPass system shall not automatically archive registrations.

**FR-006C** The EventPass system shall not automatically delete registrations.

**FR-006D** The EventPass system shall not automatically roll over registrations.

**FR-007A** The EventPass system shall display all session times in 24-hour format.

**FR-007B** The EventPass system shall identify all displayed session times as Europe/Madrid time.

**FR-008** The EventPass system shall display each session time without conversion based on the user’s device, browser, or geographic location.

**FR-009A** The EventPass system shall display the fixed activity content included in `eventpass-bootstrap-prototype.html`.

**FR-009B** The EventPass system shall provide no screen for creating activities.

**FR-009C** The EventPass system shall provide no screen for editing activities.

**FR-009D** The EventPass system shall provide no screen for deleting activities.

**FR-009E** The EventPass system shall provide no screen for rescheduling activities.

**FR-010A** The EventPass system shall allow every user to view the activities.

**FR-010B** The EventPass system shall allow every user to view the availability of each session.

**FR-010C** While displaying Activities, the EventPass system shall not display attendee names.

**FR-010D** While displaying an Activity Detail view, the EventPass system shall display the attendee names on each shared registration list for that activity.

**FR-010E** The EventPass system shall provide Edit and Delete actions only in an Activity Detail view.

**FR-011A** When a user enters a valid attendee name and submits a booking for themselves, the EventPass system shall create one registration in the selected session.

**FR-011B** When a user enters a valid attendee name and submits a booking for another person, the EventPass system shall create one registration in the selected session.

**FR-011C** While the booking dialog is open, the EventPass system shall not allow the user to change the selected session.

**FR-012** When a user submits an attendee name, the EventPass system shall remove spaces from the beginning and end of the name before validating and storing it.

**FR-013A** When the EventPass system validates the length of a trimmed attendee name, it shall consider a length between 1 and 100 characters inclusive valid.

**FR-013B** If a submitted trimmed attendee name contains zero characters, the EventPass system shall reject it and display “Enter a name.”

**FR-013C** If a submitted trimmed attendee name contains more than 100 characters, the EventPass system shall reject it and display “Use 100 characters or fewer.”

**FR-014A** The EventPass system shall accept attendee names containing international letters, internal spaces, apostrophes, and hyphens.

**FR-014B** If an attendee name contains a line break, tab, or control character, the EventPass system shall reject the attendee name.

**FR-015** When the EventPass system stores a valid attendee name, it shall preserve the submitted capitalisation, accents, and internal spaces.

**FR-016A** When a valid attendee name duplicates an attendee name already registered in the selected session, the EventPass system shall permit the new registration.

**FR-016B** The EventPass system shall treat each registration as an independent record regardless of duplicate attendee names.

**FR-017** The EventPass system shall count each current registration as exactly one occupied place regardless of duplicate attendee names.

**FR-018** The EventPass system shall calculate the available places for a session as 10 minus the number of current registrations in that session.

**FR-019A** When a registration is successfully created, the EventPass system shall decrease the available-place count for the corresponding session by one.

**FR-019B** When a registration is successfully deleted, the EventPass system shall increase the available-place count for the corresponding session by one.

**FR-019C** When an attendee name is successfully updated, the EventPass system shall leave the available-place count for the corresponding session unchanged.

**FR-020** If accepting a booking request would increase a session above 10 registrations, the EventPass system shall reject the booking request.

**FR-021A** When simultaneous booking requests compete for the last available place, the EventPass system shall accept only the first request that can be confirmed without exceeding 10 registrations.

**FR-021B** If a simultaneous booking request cannot be confirmed without exceeding 10 registrations, the EventPass system shall create no registration for that request.

**FR-021C** If a simultaneous booking request cannot be confirmed because the last available place has been taken, the EventPass system shall display “This session is now full. Your booking was not added.”

**FR-022A** While a session contains 10 registrations, the EventPass system shall display “Full · 10/10”.

**FR-022B** While a session contains 10 registrations, the EventPass system shall keep the Book action visible and disabled for that session.

**FR-023A** While a session has between 0 and 8 registrations, the EventPass system shall display its availability as “N spots left”, where N is 10 minus the number of current registrations.

**FR-023B** While a session has 9 registrations, the EventPass system shall display “1 spot left”.

**FR-024** When a user selects Edit for a registration in an Activity Detail view, the EventPass system shall allow the user to edit the attendee name of the selected registration.

**FR-025A** When an attendee name is successfully updated, the EventPass system shall apply the change only to the selected registration.

**FR-025B** When an attendee name is successfully updated, the EventPass system shall retain the registration’s existing session and position in the list.

**FR-026A** When a user selects Delete for a registration, the EventPass system shall submit deletion of the selected registration without requesting confirmation.

**FR-026B** While deletion of a registration is pending, the EventPass system shall keep the registration visible.

**FR-026C** While deletion of a registration is pending, the EventPass system shall prevent incompatible actions on that registration.

**FR-026D** When deletion of a registration succeeds, the EventPass system shall remove only the selected registration and display “Booking removed.”

**FR-026E** If deletion of a registration fails, the EventPass system shall keep the registration visible, display an error, and provide a Retry action.

**FR-027** The EventPass system shall provide no function for restoring a deleted registration.

**FR-028** The EventPass system shall display current registrations in creation order with the oldest registration first.

**FR-029** The EventPass system shall present the same shared booking state to all users and shall not create user-specific booking copies.

**FR-030A** When a user opens Activities, the EventPass system shall retrieve the current shared booking state.

**FR-030B** When a user opens an Activity Detail view, the EventPass system shall retrieve the current shared booking state.

**FR-030C** When a registration is successfully created, the EventPass system shall retrieve the current shared booking state.

**FR-030D** When a registration is successfully updated, the EventPass system shall retrieve the current shared booking state.

**FR-030E** When a registration is successfully deleted, the EventPass system shall retrieve the current shared booking state.

**FR-030F** When the user selects Refresh, the EventPass system shall retrieve the current shared booking state.

**FR-030G** While an EventPass view is active, the EventPass system shall retrieve the current shared booking state every 15 seconds.

**FR-030H** When the user returns to the EventPass browser tab, the EventPass system shall retrieve the current shared booking state.

**FR-030I** When a refresh occurs while an attendee name is being edited, the EventPass system shall preserve the unsaved draft and keyboard focus.

**FR-031A** After a registration is successfully created, the EventPass system shall return the saved shared state in every subsequent read.

**FR-031B** After a registration is successfully updated, the EventPass system shall return the saved shared state in every subsequent read.

**FR-031C** After a registration is successfully deleted, the EventPass system shall return the saved shared state in every subsequent read.

**FR-032A** If a submitted edit conflicts with a newer saved value for the same registration, the EventPass system shall detect the edit conflict.

**FR-032B** If a submitted edit conflicts with a newer saved value for the same registration, the EventPass system shall not overwrite the newer saved value.

**FR-032C** If an edit conflict occurs, the EventPass system shall retain the user’s draft until the user selects Load current value or Cancel.

**FR-032D** If an edit conflict occurs, the EventPass system shall display the current stored attendee name and provide Load current value and Cancel actions.

**FR-033A** If a registration is removed while another user is editing it, the EventPass system shall close the edit without saving and discard the draft.

**FR-033B** If a registration is removed while another user is editing it, the EventPass system shall display “This booking has already been removed.” and retrieve the current registration list.

**FR-034A** When a user selects Cancel while editing a registration, the EventPass system shall discard the unsaved draft without requesting confirmation.

**FR-034B** When a user navigates away while editing a registration, the EventPass system shall discard the unsaved draft without requesting confirmation.

**FR-035A** If one confirmed user interaction submits a create operation, the EventPass system shall create no more than one registration.

**FR-035B** If one confirmed user interaction submits an update operation, the EventPass system shall apply no more than one modification.

**FR-035C** If the user retries the same booking operation after its outcome becomes uncertain, the EventPass system shall reconcile the operation without creating an additional registration.

**FR-036** The EventPass system shall provide a manual Refresh action.

**FR-037A** If initial activity or booking data cannot be loaded, the EventPass system shall display a loading error and a Retry action instead of displaying an empty activity or registration list.

**FR-037B** If a refresh fails while booking data is already displayed, the EventPass system shall retain the displayed data, indicate that it may be out of date, and provide a Retry action.

**FR-038A** If a validation error occurs, the EventPass system shall preserve the entered attendee name.

**FR-038B** If a capacity error occurs, the EventPass system shall preserve the entered attendee name while the capacity error remains visible.

**FR-038C** If a technical or connectivity error occurs while saving, the EventPass system shall preserve the entered attendee name and provide a Retry action.

**FR-039A** When a booking is successfully created, the EventPass system shall display “Booking added.”

**FR-039B** When an attendee name is successfully updated, the EventPass system shall display “Name updated.”

**FR-039C** When a registration is successfully deleted, the EventPass system shall display “Booking removed.”

**FR-039D** When a requested activity is not found, the EventPass system shall display “Activity not found” and one action to return to Activities.

**FR-039E** When an error occurs for which `eventpass-bootstrap-prototype.html` defines user-facing text, the EventPass system shall display that text.

**FR-040** The EventPass system shall provide a direct navigation route to the detail view of each fixed activity.

**FR-041A** The EventPass system shall not calculate session end times.

**FR-041B** The EventPass system shall not display session end times.

**FR-042A** After a registration is confirmed, the EventPass system shall preserve it until a user deletes it.

**FR-042B** The EventPass system shall preserve confirmed registrations across browser closure and normal application-component restarts.

# 4. External interface requirements

## 4.1 User interface

- All user-facing text, labels, actions, validations, and system messages shall be in English.
- The interface shall use the user-facing text included in the reference prototype `eventpass-bootstrap-prototype.html`. No additional informational or privacy text shall be introduced unless explicitly required by this document.
- The interface shall be responsive and preserve all defined functions on supported desktop and mobile layouts.
- The visual design shall follow the reference prototype `eventpass-bootstrap-prototype.html` as the reference for information hierarchy, navigation, activity cards, session panels, booking dialog, inline editing, capacity states, and feedback messages.
- Buttons shall expose distinct enabled, disabled, hover, and keyboard-focus states.
- Colour alone shall not be the only means of communicating availability, errors, or actions.
- Navigation shall use an Activities home route and one detail route per fixed activity.
- The application shall not send booking emails, calendar invitations, reminders, or reports.

# 5. Integrations

No integrations with third-party applications or services are included in the defined scope. Any future integration shall be assessed and approved through the change-control process.

# 6. Non-functional requirements

## 6.1 Usability and accessibility

**NFR-001** The application shall use responsive layouts that preserve all defined functions at screen widths of 360 pixels and above.

**NFR-002** The application shall support portrait and landscape orientation on supported mobile devices.

**NFR-003** All interactive functions shall be operable using a keyboard, with visible focus indication and logical focus order.

**NFR-004** Dialogs shall expose their title and modal state to assistive technologies, retain focus while open, support Escape to close, and restore focus when closed.

**NFR-005** Status updates and validation errors shall be programmatically available to assistive technologies.

**NFR-006** The screens and operations included in scope shall meet WCAG 2.2 level AA for consultation, navigation, creation, editing, deletion, refresh, and error handling.

## 6.2 Performance and capacity

**NFR-007** With up to 20 concurrent users, the 95th percentile of read, create, edit, delete, and refresh operations shall be below 2 seconds in the agreed acceptance environment.

**NFR-008** The application shall support 10 registrations for each of the eight defined sessions.

**NFR-009** Normal catalogue and session-list operations shall provide visible progress feedback and shall disable an action while its request is pending to prevent accidental repeated submission.

## 6.3 Reliability and data integrity

**NFR-010** Registration operations shall preserve data integrity so that the capacity limit cannot be exceeded, including when several users act at the same time.

**NFR-011** Failed operations shall not be presented as successful and shall not leave a partially applied registration change.

**NFR-012** A newer saved registration value shall not be replaced by a conflicting edit without a new explicit save action based on the current value.

**NFR-013** EventPass shall retain only the current registration state and shall not provide change history, historical versions, or restoration of deleted registrations.

## 6.4 Compatibility

**NFR-014** Acceptance testing shall use the current Chrome Stable version and record the exact browser version, operating system, and test date.

**NFR-015** Acceptance testing shall cover viewport widths of 360, 768, and 1440 pixels and 200% browser zoom without loss of content or essential actions.

## 6.5 Availability

**NFR-016** EventPass shall be continuously available for the duration of the pilot, except during planned maintenance or circumstances outside the application's control.

**NFR-017** EventPass shall not define or enforce an operating schedule.

# 7. Software / hardware

EventPass shall be accessible from computers and mobile devices in accordance with the compatibility requirements in section 6.4.

Specific software, hardware, infrastructure, architecture, development tools, and implementation technologies are not defined in this requirements document and shall not constrain the application design.

# 8. Security requirements

## 8.1 Access and permissions

**SEC-001** EventPass shall be accessible to any person who has legitimately accessed the corporate intranet from which the application is published, without requiring registration, sign-in, or authentication within EventPass.

**SEC-002** EventPass shall not apply additional identity, group, role, or permission controls.

**SEC-003** All users accessing EventPass shall have the same application permissions and shall be able to view activities and registration lists and to create, edit, or delete any registration.

**SEC-004** Registrations shall not be associated with an individual user account or user identity.

**SEC-005** EventPass shall not store the identity of the user who creates, edits, or deletes a registration and shall not provide a functional change history.

**SEC-006** The application shall communicate the shared nature of the registration lists using only the text included in the reference prototype `eventpass-bootstrap-prototype.html`.

## 8.2 Data protection and application security

**SEC-007** The attendee name shall be the only personal data that EventPass requests from and stores about an attendee. EventPass may store the internal metadata required to identify, order, associate, persist, and safely update each registration.

**SEC-008** User-entered names shall be validated and handled safely so that entered content cannot alter the intended behaviour or presentation of the application.

**SEC-009** Information shall be protected during transmission in accordance with the customer's applicable security policies.

**SEC-010** The user who registers another person is responsible for having that person's knowledge or authorisation. EventPass shall not request or store evidence of that authorisation.

## 8.3 Confidentiality, integrity, and availability

Confidentiality, integrity, and availability controls shall comply with the policies maintained by the customer IT department.

# 9. Out of scope

- User roles, administrators, approvers, registration owners, or permission differences inside EventPass.
- Additional authentication or authorisation controls within EventPass.
- An administration screen for activities, descriptions, facilitators, rooms, schedules, capacity, or languages.
- Creating, deleting, cancelling, rescheduling, or temporarily suspending an activity or session.
- Management of multiple calendar weeks or date-specific sessions.
- Navigation between past, current, or future weeks.
- Automatic creation, reset, rollover, or archiving of sessions or registrations between weeks.
- Waiting lists, booking priorities, approvals, or eligibility rules.
- Duplicate-name prevention or limits on how many sessions one person may book.
- Evidence or management of consent or authorisation for registrations made on behalf of another person.
- Email, Teams, push, or SMS notifications; reminders; calendar invitations; and attendance tracking.
- Payments, reporting, analytics, exports, imports, and dashboards.
- Automatic time-zone conversion or localisation into languages other than English.
- Separate user-specific registration copies; booking information must remain shared.
- Change history, identification of the user performing an operation, restoration of deleted registrations, and historical-state consultation.
- Calculation or display of session end times.
- Instantaneous real-time synchronization beyond the defined refresh events.
