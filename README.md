# Academic Integrity Case Management System

## Visual Project Walkthrough

[![View Project Walkthrough](https://img.shields.io/badge/View_Project_Walkthrough-PDF-003143?style=for-the-badge&logo=adobeacrobatreader)](docs/Academic-Integrity-Project-Walkthrough.pdf)

Explore the application interface, case management workflow,
role-based permissions, and technical architecture without
installing the application.

---


A Windows desktop educational prototype that translates the five-page on-campus academic integrity case report into a guided, role-aware workflow. Originally developed as a collaborative COMP 2210 course project by Arun and Kismat; modernized in a single-window WinForms design inspired by the myTRU portal.

## Features

- Teal-and-white demo login, case dashboard, search and scrollable workspace.
- Multiple cases per student, with unique case IDs and independent saved sections.
- Draft and release a faculty report; student acknowledgment; faculty follow-up; department chair and dean review.
- Separate faculty and student comments, role-aware page navigation, service-layer edit checks, and locked submitted steps.
- Local XML storage, revision checks, draft deletion with confirmation, and aggregate Python statistics.

## Getting started

Requires Windows, Visual Studio 2022 with **.NET desktop development** and the **.NET Framework 4.8 targeting pack**. Open `AcademicIntegrity.sln`, build, then press F5. Python 3 is optional for statistics and their tests.

### Sample accounts

| Role | Username | Password |
|---|---|---|
| Faculty | `faculty` | `faculty` |
| Student | `stu-DEMO-001` | `student` |
| Other student | `stu-DEMO-002` | `student` |
| Department chair | `chair` | `chair` |
| Dean | `dean` | `dean` |

Use fictional student numbers such as `DEMO-001` when creating reports. The login screen also offers sample account selection. Faculty can save a draft or release a completed report to that student's matching demo account. The chair and dean see cases when the preceding step is submitted. Student statements are hidden from faculty in the app; the chair and dean can read them, not edit them. Faculty can see the student acknowledgment read-only. Students cannot access chair/dean or faculty follow-up pages.

## Project structure

```text
AcademicIntegrity.sln
src/AcademicIntegrity/
  Forms/MainForm.cs         # Single-window UI
  Models/CaseRecord.cs      # Case and workflow models
  Services/CaseRepository.cs # Demo identity, persistence and authorization
  Program.cs
  AcademicIntegrity.csproj
scripts/case_statistics.py
tests/WorkflowTests/       # C# workflow test executable
tests/test_case_statistics.py
docs/manual-testing.md
```

## Testing

From a Visual Studio Developer PowerShell:

```powershell
msbuild AcademicIntegrity.sln /restore /p:Configuration=Release
msbuild tests/WorkflowTests/WorkflowTests.csproj /p:Configuration=Release
.\tests\WorkflowTests\bin\Release\WorkflowTests.exe
python -m unittest discover -s tests -v
```

See [manual testing](docs/manual-testing.md) for the UI checklist. GitHub Actions runs the Windows build, C# workflow checks and Python tests on push and pull requests.

## Local storage and limitations

Case files are stored in `%LOCALAPPDATA%\AcademicIntegrityDemo\Cases-v2`, outside the repository. The old TSV data is not migrated or deleted. Use fictional data only: shared sample passwords, plaintext local files, and application-level role checks are not secure authentication or protection against someone accessing the underlying filesystem. This is a single-user desktop demo, not an official TRU system, and it does not synchronize across computers. Typed sign-offs are not verified digital signatures; evidence is recorded as a reference/description, not uploaded; no emails or real case packages are transmitted. Dean completion is a demo workflow endpoint, not an academic integrity decision. Institutional deployment would require secure identity, server-side authorization, audit logging, encrypted storage, evidence handling and policy review.

Inspired by the user-supplied TRU on-campus case report (May 2020) and myTRU portal design. No affiliation or endorsement is implied.
