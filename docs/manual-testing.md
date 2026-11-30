# Windows verification checklist

Use fictional records only. Build in Visual Studio before merging.

- [ ] All seven forms open in the Windows Forms designer.
- [ ] Each demo role can sign in; invalid credentials are rejected.
- [ ] Faculty can create two different fictional cases, reject a duplicate student number and edit an existing record without changing its number.
- [ ] Opening a missing student number gives a message instead of an empty editable report.
- [ ] Opening the first case and second case shows their own saved review fields and comments.
- [ ] Student and faculty review controls correspond to the intended roles; verify the two date controls match their labels.
- [ ] Department review choices are mutually exclusive; unauthorized users cannot save.
- [ ] Faculty and student comments remain separate and preserve line breaks.
- [ ] Closing a form returns to the dashboard/previous form without an ObjectDisposedException.
- [ ] Cancel deletion leaves records untouched; confirm deletion removes only the selected case and its sections.
- [ ] Python tests pass, and optional statistics report the expected count.

Known limitations: this is a single-user demo with plaintext local files and shared role passwords, one case per student per year, no institutional identity or access-control integration. No migration of historical coursework files is included.
