# Appointment manager wireframe

Main task: add and manage a fictional pet appointment.

```text
┌────────────────── VetCare Appointments ───────────────────┐
│ Pet name       [ txtPetName                             ] │
│ Owner name     [ txtOwnerName                           ] │
│ Date and time  [ dtpAppointment                         ] │
│                [ ] chkFollowUp  Follow-up appointment     │
│                [ btnAdd  Add ]                            │
│                                                          │
│ [ lstAppointments: appointment, owner, time, state     ] │
│ [                                                      ] │
│                                                          │
│ [btnReschedule] [btnCancel] [btnRemove]                   │
│ lblStatus: Ready / action result                         │
└──────────────────────────────────────────────────────────┘
```

`btnAdd` validates both names and a future time before adding; it selects the new item and updates `lblStatus`. `btnReschedule` changes the selected active appointment to the chosen future time. `btnCancel` marks the selected visit canceled after confirmation. `btnRemove` removes the selected row after confirmation. A missing selection shows a friendly message. Choosing No preserves the appointment.

Keyboard tab order: `txtPetName` (0), `txtOwnerName` (1), `dtpAppointment` (2), `chkFollowUp` (3), `btnAdd` (4), `lstAppointments` (5), `btnReschedule` (6), `btnCancel` (7), `btnRemove` (8). Enter activates Add. The list and inputs resize with the window; action buttons and status stay near the bottom.

Heuristics: visible labels aid recognition; `lblStatus` provides feedback; confirmation and validation prevent errors; consistent action names aid recognition and recovery.
