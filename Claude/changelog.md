# Changelog — DIT DIARY PORTAL

> Update this file after every session where changes are made or new discoveries found.

---

## 2026-06-27 — Initial Full Codebase Review

### Reviewed Files
- Program.cs, appsettings.json, DIT_DIARY_PORTAL.csproj
- Data/AppDbContext.cs, Services/ApplicationDbContext.cs (dead file)
- All 20 entity models in Models/Entities/
- All 14 DTOs in Models/DTO/
- All 12 service files in Services/
- All 12 interface files in Interfaces/
- Helpers/FileProcessingHelper.cs
- Components/Layout/NavMenu.razor
- Components/Pages/HomeDashboard.razor
- Components/Pages/Project/ProjectDashboard.razor
- Components/Pages/Project/ProjectDetails.razor
- Components/Pages/Project/ProjectEntryDialog.razor (7-tab dialog, 1733 lines)

### Findings
- 13 bugs identified (B1–B13) — see `Claude/bugs-and-issues.md`
- 6 security issues identified (S1–S6)
- 6 missing error handling items (E1–E6)

### Changes Made
- Created `CLAUDE.md` (root) — build commands, architecture summary, known bugs
- Created `Claude/architecture.md` — full architecture reference
- Created `Claude/bugs-and-issues.md` — all bugs, security issues, missing error handling
- Created `Claude/db-schema.md` — all tables, entities, DbSets, keys
- Created `Claude/code-patterns.md` — patterns, conventions, EF Core patterns
- Created `Claude/session-rules.md` — production rules for every session
- Created `Claude/changelog.md` — this file

### No Production Code Changed
Zero changes to any .cs, .razor, .json, or .csproj files.
All changes are in CLAUDE.md and the Claude/ memory folder only.

---

<!-- Add new entries below in the same format -->
