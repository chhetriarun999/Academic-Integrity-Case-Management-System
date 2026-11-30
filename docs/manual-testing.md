# Windows UI verification

Use fictional data only. Build the solution before running these checks.

- Sign in as faculty; resize/maximize; verify the header and sidebar remain readable, all pages scroll, and footer buttons remain reachable. No secondary workflow windows should open.
- Create two reports for DEMO-001 and one for DEMO-002. Save drafts, reopen them and confirm IDs and names remain correct. Release completed reports with required evidence references and notices.
- Sign out; sign in as stu-DEMO-001 / student. Only released matching cases should appear. Faculty report is read-only; student response and comments are editable. Confirm multiline comments survive restart.
- Sign back in as faculty. Student remarks page must be absent, acknowledgment read-only, and unrelated case data must not appear. Try submitting faculty follow-up before student response: it must be blocked until seven days after release.
- Submit a student response, then faculty follow-up. Sign in as chair, submit review, then sign in as dean and submit review. A No decision requires an explanation. Submitted steps are locked.
- Verify only faculty can delete drafts and released cases are protected.
- Check keyboard navigation, resizing, 100% and 125% Windows scaling, and a smaller window. Check all visible Previous/Next buttons and unsaved-change warnings.
- Run the C# and Python tests described in README. Confirm no actual records are tracked by Git.
