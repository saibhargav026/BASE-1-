# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run Commands

```bash
# Restore packages
dotnet restore

# Build
dotnet build

# Run (development)
dotnet run

# Publish (production)
dotnet publish -c Release -o ./publish
```

No test project exists in this solution. There are no linting or formatting tools configured.

## Project Overview

**DIT DIARY PORTAL** — An internal MIS (Management Information System) for the IT Department of Union Bank of India. It tracks projects, budgets, audits, manpower, network infra, SMS expenditure, vendor contracts, social media issues, hyperautomation processes, and PMS tickets.

**No authentication or authorization exists anywhere.** Any user who can reach the URL has full read/write/delete access to all modules.

## Tech Stack

- **ASP.NET Core 8.0 Blazor Server** with Interactive Server Rendering (`@rendermode InteractiveServer`)
- **Oracle Database** (schema: `DIT_DIARY`) via `Oracle.EntityFrameworkCore 8.23.40`
- **MudBlazor 9.3.0** — all UI components are MudBlazor (Material Design). Use `MudDialog`, `MudDataGrid`, `MudChart`, `MudSnackbar` etc.
- **ClosedXML 0.105.0** — Excel import/export throughout every module
- **Dapper 2.1.66** — referenced but used only in `AuditService` raw SQL queries; all other data access is EF Core

## Architecture

### Dependency Injection & DbContext Pattern

`PooledDbContextFactory<AppDbContext>` is used (not `AddDbContext`). A scoped `AppDbContext` is created from the factory at startup:

```csharp
builder.Services.AddPooledDbContextFactory<AppDbContext>(options => options.UseOracle(connectionString));
builder.Services.AddScoped(sp => sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());
```

All 12 domain services are registered as **Scoped**. The active connection string key is `"OracleDb"` in `appsettings.json`.

### Service Layer Pattern

Every module follows: `IXxxService` interface → `XxxService` implementation → injected into `.razor` page via `@inject`.

| Interface | Service | Module |
|-----------|---------|--------|
| `IProjectMasterService` | `ProjectMasterService` | Project Management |
| `IManpowerService` | `ManpowerService` | Manpower Location |
| `IBudgetService` | `BudgetService` | Budget Utilization |
| `IAuditService` | `AuditService` | Audit (IS + RBI) |
| `INetworkService` | `NetworkService` | Network Infra |
| `IAppInventoryService` | `AppInventoryService` | Application Inventory |
| `IVendorService` | `VendorService` | Vendor Contracts (FMS + AMC/ATS) |
| `ISmsService` | `SmsService` | SMS Expenditure |
| `ISocialMediaService` | `SocialMediaService` | Social Media |
| `IPmsService` | `PmsService` | PMS Tickets |
| `IHyperAutoService` | `HyperAutoService` | Hyperautomation |
| `ITeamManagementService` | `TeamManagementService` | Team Management |

### Oracle Trigger-Generated Columns (CRITICAL)

These columns are computed by Oracle triggers — EF Core must never include them in INSERT/UPDATE:

| Table | Computed Column |
|-------|----------------|
| `PROJECTS_MASTER` | `ProjectCode` |
| `PROJECT_MILESTONE_DETAILS` | `MilestoneCode` |
| `PROJECT_ISSUE_DETAILS` | `IssueCode` |
| `PROJECT_RESOURCE_DETAILS` | `ResourceCode` |
| `DOCUMENT` | `DocCode` |

All are configured with `.ValueGeneratedOnAddOrUpdate()` in `AppDbContext.OnModelCreating`. After any `SaveChangesAsync()` that inserts one of these entities, you **must** call `await _context.Entry(entity).ReloadAsync()` to get the Oracle-generated code back.

### EF Core Tracking Collision Prevention

Before calling `_context.Update(entity)`, always detach any locally tracked instance first:

```csharp
var local = _context.Set<T>().Local.FirstOrDefault(e => e.Id == entity.Id);
if (local != null) _context.Entry(local).State = EntityState.Detached;
_context.Update(entity);
```

### Page Structure

Each module has two pages:
- `XxxDashboard.razor` — Charts and KPI cards (read-only, uses `MudChart`)
- `XxxDetails.razor` — Data grid with CRUD, Excel import/export (`MudDataGrid`)

The **Project module** is the most complex:
- `ProjectDetails.razor` — lists all projects with delete
- `ProjectEntryDialog.razor` — 7-tab MudDialog (1733 lines): General Info → Ownership → Financials → Milestones → Issues → Resources → Documents
- Tabs 0/1/2 all call `SaveProjectGeneralAsync()` (same function, different tab index)
- Tabs 3–6 use a "batch list" pattern: items are added to a local `List<T>`, saved all at once on "Save & Next"
- In edit mode, existing child records are loaded into those local lists on `OnInitializedAsync` when `ProjectCode` is set

### Data Models

Two Project entities exist — do not confuse them:
- `ProjectsMaster` → `PROJECTS_MASTER` schema `DIT_DIARY` — new-style, full relational model with Oracle trigger for `ProjectCode`
- `ProjectMaster` → `PROJECT_MASTER` (no schema) — legacy flat table, 81 columns, used only for bulk Excel import/export, cost stored as string

### Excel Handling Pattern

- All Excel upload handlers must copy the incoming `Stream` to a `MemoryStream` first (ClosedXML requires a seekable stream):
  ```csharp
  using var ms = new MemoryStream();
  await fileStream.CopyToAsync(ms);
  ms.Position = 0;
  using var workbook = new XLWorkbook(ms);
  ```
- Generic helper: `FileProcessingHelper.ExportToExcel<T>()` and `ImportFromExcel<T>()` via reflection — used for simple flat entities
- Services with complex column mapping (Project, SMS, SocialMedia, Vendor) do their own manual row mapping

### AsNoTracking Usage

All read-only queries use `.AsNoTracking()`. Only omit it when you need change tracking for an update immediately after.

### Budget Fiscal Year Quarters

Q1 = Apr–Jun, Q2 = Jul–Sep, Q3 = Oct–Dec, Q4 = Jan–Mar (Indian fiscal year, not calendar year).

### Commented-Out Nav Items

These routes/pages exist in code but are hidden in `NavMenu.razor`:
- Vendor Contracts (`vendor/dashboard`, `vendor/details`)
- Application Inventory
- Helpdesk Performance
- ITSM
- Tech Infra Online Issues

## Known Bugs (Do Not Fix Without Explicit Instruction)

| ID | File | Bug |
|----|------|-----|
| B1 | `Program.cs:43-60` | `AddServerSideBlazor()` called twice — duplicates HubOptions |
| B2 | `AppDbContext.cs:47,105` | `base.OnModelCreating(modelBuilder)` called twice |
| B3 | `HomeDashboard.razor` | All KPI and chart data is hardcoded, not from DB |
| B4 | `ProjectDashboard.razor` | `int currentYear = 2025` hardcoded instead of `DateTime.Now.Year` |
| B5 | `ProjectDetails.razor` | `_yearFilter` dropdown exists but `FilteredProjects` LINQ never uses it |
| B6 | `ManpowerService.cs` | `FilterStaff()` ignores all parameters, returns full list |
| B7 | `SmsService.cs` | Two conflicting `GetDashboardStats` overloads (3-param and 4-param) |
| B8 | `AuditService.cs` | DB connection not closed on exception in `GetAuditSummaryByTypeAsync` |
| B9 | `AuditService.cs` | `UploadRbiAuditDataAsync` passes raw stream to XLWorkbook (not MemoryStream copy) |
| B10 | `HyperAutoService.cs` | Missing `ms.Position = 0` after `CopyToAsync` before `XLWorkbook(ms)` |
| B11 | `ProjectDetails.razor` | `DeleteProject` triggers two dialogs (MudMessageBox + ShowMessageBox) |
| B12 | `AppDbContext.cs` | `OnModelCreating` sets `.ToTable()` for child tables twice |
| B13 | `Services/ApplicationDbContext.cs` | Dead empty class, serves no purpose |

## Security Issues (Do Not Fix Without Explicit Instruction)

| ID | Issue |
|----|-------|
| S1 | Plaintext DB passwords committed in `appsettings.json` |
| S2 | `LiveConn` connection string is empty — will throw if selected |
| S3 | No authentication or authorization on any page |
| S4 | `TeamManagementService` uses `object entity` for EF Core Add/Update/Delete — unsafe |
| S5 | `AuditService` uses raw string-concatenated SQL (Dapper) — potential injection |
| S6 | `Document.FileContent` (BLOB) served without size or type validation |
