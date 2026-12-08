# Interface audit

Audited interface: the supplied WinForms shell (`Form1.Designer.cs` before conversion) and the supplied appointment console prototype. The main user task is managing a pet appointment.

| Priority | Location | Usability issue and heuristic | User impact | Fix |
| --- | --- | --- | --- | --- |
| High | WinForms window, only button | "Hello World" gives no appointment workflow (match with user task, recognition) | Users cannot add or find an appointment. | Show named pet and owner fields, date and time, a list, and clear action buttons. |
| High | Console `Reschedule` and `Cancel` | Results appear in console text only (visibility of system status) | In a graphical app, users would have no visible feedback after a change. | Refresh the list row and set `lblStatus` after each successful action. |
| High | Console `Cancel` | Cancellation happens immediately (error prevention and recovery) | An accidental action changes appointment state. | Ask for confirmation; choosing No leaves it intact. |
| Medium | Console `Reschedule` | Invalid past dates are rejected after entry without an input cue (error prevention) | Users may repeatedly choose unusable times. | Use a date picker with today's minimum and a friendly future-time check. |
| Medium | WinForms window | Generic `Form1` title and `button1` name (consistency) | Users and maintainers cannot identify controls easily. | Use a descriptive title and named controls. |

The highest-priority issue for the presentation is the missing appointment workflow in the original WinForms window. The fix gives users a labeled form and a list that shows added appointments.

## 60-second presentation outline

1. Show the original interface audit: the single "Hello World" button prevented the main task.
2. Show the new pet and owner fields, date picker, Add button, and appointment list.
3. Add a fictional appointment, then show the status message and list entry.
4. Try a blank field and decline removal to demonstrate error prevention.
