# Academic Integrity Case Management System

A C# Windows Forms desktop prototype that digitizes a multi-stage academic integrity case-reporting workflow. Originally developed as a collaborative COMP 2210 (Programming Methods) project at Thompson Rivers University.

> **Educational demonstration only.** This is not an official university system. Do not enter real student information or use it for institutional decisions. Demo login and local files are not secure authentication or encrypted records storage.

## Features

- Seven Windows Forms screens covering login, dashboard, case report, student/faculty review, department/dean review, and separate faculty/student comments.
- Demonstration role-based editing for faculty, students and department reviewers.
- Create, open, edit and delete case reports with input validation and delete confirmation.
- Local tab-separated case index and separate per-case workflow files.
- Python command-line statistics for counting cases and distinct student numbers.
- Original Windows Forms designer files and embedded resources retained.

## Technology

C# · .NET Framework 4.8 · Windows Forms · Python 3 (optional statistics) · Git

## Structure

```text
AcademicIntegrity.sln
src/AcademicIntegrity/
  AcademicIntegrity.csproj
  Program.cs
  App.config
  Forms/                  # Forms, Designer.cs and .resx together
  Services/CaseStore.cs   # Local case file operations
  Properties/             # Assembly, resources and settings
scripts/case_statistics.py
tests/test_case_statistics.py
docs/manual-testing.md
.github/workflows/build.yml
```

## Run locally (Windows)

1. Install Visual Studio 2022 with the **.NET desktop development** workload and .NET Framework 4.8 targeting pack.
2. Open `AcademicIntegrity.sln`.
3. Build the solution and press F5.

### Demo accounts

| Role | Username | Password |
|---|---|---|
| Faculty | `faculty` | `faculty` |
| Student | `stu-demo` | `student` |
| Department chair / dean | `department` | `department` |

Use fictional names and student numbers only. Faculty can create a report; open a saved case on the dashboard before accessing later stages. The demo permits one report per student number per year. Demo student accounts are not tied to real identities or individual access permissions.

## Storage and statistics

The refactor uses `Documents/Academic Integrity Demo/<year>/cases.tsv` and a separate directory for each case's workflow sections. Earlier coursework data in `Documents/COMP2210 Reports` is not migrated or modified. Do not manually mix old master files into the new format.

For optional statistics (Python 3, standard library only):

```powershell
python scripts/case_statistics.py "$env:USERPROFILE\Documents\Academic Integrity Demo\2026\cases.tsv"
python -m unittest discover -s tests
```

Use the appropriate year and Documents location for your computer. Deleting a case shows the updated count inside the C# app; the Python utility can also be run separately.

## Verification and limitations

GitHub Actions builds the solution on Windows and runs Python unit tests. See [manual testing](docs/manual-testing.md) for the Windows UI workflow. The app is a learning prototype: authentication, authorization, privacy, audit logging, concurrency, and secure deployment require further work. Review the rights to embedded university branding before distributing beyond the portfolio. Original contributors and Git history are preserved. Generated files and sample report dumps are excluded from the working tree; earlier Git history remains unchanged.
