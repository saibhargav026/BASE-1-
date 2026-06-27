# Session Rules — DIT DIARY PORTAL

These rules are strict and non-negotiable. Follow them every session, every change.

---

## Before Giving ANY Fix or Feature

1. **Read the exact file(s)** mentioned — never go from memory alone
2. **Check the service file** (backend logic)
3. **Check the razor page** (frontend binding, event handlers)
4. **Check the entity class** (DB column names, key config)
5. **Check the interface** (method signatures)
6. **Verify the DB schema** in `Claude/db-schema.md`
7. Only THEN write the solution

---

## When Writing a Fix

- State: exact file path, exact function name, exact line numbers
- Give the **complete updated function/section** — never partial code, never "..." placeholders
- If the fix touches multiple files → give ALL changed files together
- Match the existing code style exactly (variable names, spacing, comment style)
- Never add extra features, abstractions, or cleanup beyond what was asked
- Never rename DB columns, table names, or Oracle schema names

---

## What NOT to Do

- Do NOT change any production code file without explicit user instruction
- Do NOT create new files in the project without permission
- Do NOT add error handling, validation, or fallbacks for scenarios that don't exist yet
- Do NOT add comments explaining what the code does — only add comments when the WHY is non-obvious
- Do NOT introduce new packages, patterns, or abstractions beyond what the project already uses
- Do NOT change existing API response shapes, DTO field names, or DB mappings

---

## Files You CAN Edit Freely (Without Permission)

Files in the `Claude/` folder only:
- `Claude/architecture.md`
- `Claude/bugs-and-issues.md`
- `Claude/db-schema.md`
- `Claude/code-patterns.md`
- `Claude/session-rules.md`
- `Claude/changelog.md`
- `CLAUDE.md` (root)

---

## After Each Session or Major Discovery

Update `Claude/changelog.md` with:
- Date
- What was fixed/added/discovered
- Which files were changed

---

## Known Safe Patterns to Reuse

| Scenario | Pattern |
|----------|---------|
| Excel upload | Copy to MemoryStream, set Position=0, then XLWorkbook |
| Oracle trigger codes | SaveChangesAsync + ReloadAsync |
| EF Update | Detach local tracked entity first |
| EF Read | Always AsNoTracking() |
| Cascade delete | Wrap in BeginTransactionAsync() |
| UI notification | ISnackbar.Add(msg, Severity.X) |
| Confirm dialog | IDialogService.ShowMessageBox() — use ONCE, not twice |

---

## Architecture Reminders

- No auth anywhere — any user = full access
- Active DB: `OracleDb` connection string (localhost:1521)
- All services: Scoped DI
- Blazor: Interactive Server render mode on all pages
- SignalR max message: 10MB (for large Excel uploads)
- MudBlazor is the ONLY UI library — do not mix with Bootstrap components

---

## Checking This File

At the start of every new session working on this project:
1. Read `CLAUDE.md` (root)
2. Read `Claude/architecture.md`
3. Read `Claude/bugs-and-issues.md`
4. Read `Claude/code-patterns.md`
5. Read `Claude/session-rules.md` (this file)
6. Read `Claude/changelog.md`
