# Architecture Reference — DIT DIARY PORTAL

## What This App Is
Internal MIS for IT Department, Union Bank of India.
Tracks: Projects, Budget, Audit, Manpower, Network Infra, SMS Expenditure, Vendor Contracts, Social Media, PMS Tickets, Hyperautomation.
**No login. No auth. Full access to all users.**

---

## Stack
| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 8.0 Blazor Server |
| UI | MudBlazor 9.3.0 (Material Design) |
| Database | Oracle (schema: DIT_DIARY) |
| ORM | Oracle.EntityFrameworkCore 8.23.40 |
| Excel | ClosedXML 0.105.0 |
| Raw SQL | Dapper 2.1.66 (AuditService only) |

---

## DI Setup (Program.cs)
- `AddPooledDbContextFactory<AppDbContext>` + scoped `AppDbContext` from factory
- Active connection: `"OracleDb"` in appsettings.json
- All 12 services registered as **Scoped**
- **BUG B1**: `AddServerSideBlazor()` called twice (lines 43-60)

---

## Module Map

| Module | Dashboard Route | Details Route | Service | DB Tables |
|--------|----------------|---------------|---------|-----------|
| Project Management | `/project/dashboard` | `/project/details` | `ProjectMasterService` | `PROJECTS_MASTER`, `PROJECT_MILESTONE_DETAILS`, `PROJECT_ISSUE_DETAILS`, `PROJECT_RESOURCE_DETAILS`, `DOCUMENT` |
| Budget Utilization | `/budget/dashboard` | `/budget/details` | `BudgetService` | `BUDGET_UTILIZATION` |
| Audit | `/audit/dashboard` | `/audit/details` | `AuditService` | `AUDIT_IS`, `AUDIT_RBI`, `RBI_ITE_DATA`, `VERTICAL_MAPPING_RBI_ITE` |
| Manpower | `/manpower/dashboard` | `/manpower/details` | `ManpowerService` | `MANPOWER_DETAILS` |
| Network Infra | `/network/dashboard` | `/network/details` | `NetworkService` | `NETWORK_INVENTORY` |
| SMS Expenditure | `/sms/dashboard` | `/sms/details` | `SmsService` | `SMS_EXPENDITURE` |
| Social Media | `/socialmedia/dashboard` | `/socialmedia/details` | `SocialMediaService` | `SOCIAL_MEDIA` |
| PMS | `/pms/dashboard` | `/pms/details` | `PmsService` | `PMS_TICKET_STATUS` |
| Hyperautomation | `/hyperautomation/dashboard` | `/hyperautomation/details` | `HyperAutoService` | `HYPER_AUTOMATION_DETAILS` |
| Vendor Contracts | `/vendor/dashboard` | `/vendor/details` | `VendorService` | `FMS_DETAILS`, `AMC_ATS` |
| App Inventory | (hidden in nav) | (hidden in nav) | `AppInventoryService` | `APPLICATION_INVENTORY` |
| Team Management | `/team` | — | `TeamManagementService` | `DEPARTMENTS`, `SECTIONS`, `EMPLOYEE_MASTER` |

---

## Page Pattern (Every Module)
```
XxxDashboard.razor   → Charts (MudChart) + KPI cards. Read-only. Calls GetXxxAsync() on init.
XxxDetails.razor     → MudDataGrid with CRUD + Excel import/export.
XxxEntryDialog.razor → MudDialog for add/edit (Project module only uses this heavy pattern)
```

---

## Oracle Trigger-Generated Columns (MUST KNOW)
After SaveChangesAsync(), these columns are populated by Oracle triggers.
EF Core does NOT know the value until you call `ReloadAsync()`.

| Table | Computed Column | Config in EF |
|-------|----------------|--------------|
| PROJECTS_MASTER | ProjectCode | ValueGeneratedOnAddOrUpdate |
| PROJECT_MILESTONE_DETAILS | MilestoneCode | ValueGeneratedOnAddOrUpdate |
| PROJECT_ISSUE_DETAILS | IssueCode | ValueGeneratedOnAddOrUpdate |
| PROJECT_RESOURCE_DETAILS | ResourceCode | ValueGeneratedOnAddOrUpdate |
| DOCUMENT | DocCode | ValueGeneratedOnAddOrUpdate |

**Pattern after insert:**
```csharp
_context.ProjectsMaster.Add(entity);
await _context.SaveChangesAsync();
await _context.Entry(entity).ReloadAsync(); // Gets Oracle-generated ProjectCode
```

---

## EF Core Tracking Collision Prevention
Before Update, always detach any locally cached version:
```csharp
var local = _context.Set<T>().Local.FirstOrDefault(e => e.Id == entity.Id);
if (local != null) _context.Entry(local).State = EntityState.Detached;
_context.Update(entity);
await _context.SaveChangesAsync();
```

---

## Excel Upload Pattern (MUST FOLLOW)
ClosedXML needs a seekable stream. Always copy first:
```csharp
using var ms = new MemoryStream();
await fileStream.CopyToAsync(ms);
ms.Position = 0; // REQUIRED — do not skip
using var workbook = new XLWorkbook(ms);
```
**BUG B9/B10**: `AuditService.UploadRbiAuditDataAsync` and `HyperAutoService.UploadExcelAsync` are missing this pattern.

---

## Budget Fiscal Year Quarters
Indian fiscal year (April start):
- Q1 = April, May, June
- Q2 = July, August, September
- Q3 = October, November, December
- Q4 = January, February, March

---

## Two Project Entities — Do NOT Mix
| Entity | Table | Schema | Purpose |
|--------|-------|--------|---------|
| `ProjectsMaster` | `PROJECTS_MASTER` | `DIT_DIARY` | New-style, full relational, Oracle trigger for ProjectCode |
| `ProjectMaster` | `PROJECT_MASTER` | (none) | Legacy flat, 81 columns, bulk Excel import/export only, cost as string |

---

## AppDbContext Notes
- **BUG B2**: `base.OnModelCreating(modelBuilder)` called at line 47 AND line 105 (twice)
- **BUG B12**: `.ToTable()` for child tables configured twice in OnModelCreating
- Contains inline LINQ join: `GetProjectMemberDetailsAsync()` — ProjectsMaster → GroupMaster → GroupMemberMaster

---

## AsNoTracking Rule
All read-only queries use `.AsNoTracking()`. Only omit when change tracking is needed immediately after for an update.

---

## Commented-Out Modules (Code Exists, Nav Hidden)
- Vendor Contracts, Application Inventory, Helpdesk Performance, ITSM, Tech Infra Online Issues
- Pages and services exist — they just aren't linked in NavMenu.razor
