# Bugs, Security Issues & Missing Error Handling
## DIT DIARY PORTAL — Full Audit (June 2026)

> **Rule**: Never fix any of these without explicit user instruction. This is production code.

---

## BUGS

### B1 — AddServerSideBlazor() Called Twice
- **File**: `Program.cs` lines 43–60
- **Problem**: `AddServerSideBlazor()` called at line 43 AND line 52. Duplicates HubOptions (10MB limit registered twice). The Circuit options on line 57 are only applied to the second registration but the first one wins.
- **Fix needed**: Merge both into one call with both `.AddHubOptions()` and `.AddCircuitOptions()` chained.

### B2 — OnModelCreating Called Twice
- **File**: `Data/AppDbContext.cs` lines 47 and 105
- **Problem**: `base.OnModelCreating(modelBuilder)` called at start AND end of the method. Can reset EF Core metadata.
- **Fix needed**: Remove the duplicate call at line 105.

### B3 — HomeDashboard Hardcoded Data
- **File**: `Components/Pages/HomeDashboard.razor`
- **Problem**: All KPI cards (Budget ₹45,000, Audit "Compliant", Manpower "14 Members") and chart data `{25,35,20,20}` are static strings. No service calls.
- **Fix needed**: Wire up actual service calls to populate cards dynamically.

### B4 — Year Hardcoded in ProjectDashboard
- **File**: `Components/Pages/Project/ProjectDashboard.razor`
- **Problem**: `int currentYear = 2025` hardcoded in `GenerateFinancialYears()`.
- **Fix needed**: Replace with `DateTime.Now.Year`.

### B5 — Year Filter Dropdown Does Nothing in ProjectDetails
- **File**: `Components/Pages/Project/ProjectDetails.razor`
- **Problem**: `_yearFilter` dropdown is shown but `FilteredProjects` LINQ query never filters by it.
- **Fix needed**: Add year filter condition to the LINQ expression.

### B6 — FilterStaff() Ignores All Parameters
- **File**: `Services/ManpowerService.cs` — `FilterStaff()` method
- **Problem**: Method accepts location/designation/search parameters but returns the full unfiltered list regardless.
- **Fix needed**: Apply `.Where()` conditions using the parameters.

### B7 — Two Conflicting GetDashboardStats Overloads
- **File**: `Services/SmsService.cs`
- **Problem**: Two overloads exist — `GetDashboardStats(data, yearFilter, viewType)` (3-param) at line 41 and `GetDashboardStats(data, yearFilter, viewType, monthFilter)` (4-param) at line 227. Both do different logic. Callers may hit the wrong one.
- **Fix needed**: Remove the 3-param overload; always use the 4-param version.

### B8 — DB Connection Not Closed on Exception in AuditService
- **File**: `Services/AuditService.cs` — `GetAuditSummaryByTypeAsync()`
- **Problem**: Manually opens Oracle ADO.NET connection but the `catch` block may not close it if an exception occurs mid-query.
- **Fix needed**: Wrap in `using` statement or add `finally { conn.Close(); }`.

### B9 — Raw Stream Passed to XLWorkbook in AuditService
- **File**: `Services/AuditService.cs` — `UploadRbiAuditDataAsync()`
- **Problem**: `fileStream` passed directly to `new XLWorkbook(fileStream)` without MemoryStream copy. Blazor's `IBrowserFile.OpenReadStream()` is not seekable.
- **Fix needed**: Copy to MemoryStream first (`ms.Position = 0` after copy).

### B10 — Missing ms.Position = 0 in HyperAutoService
- **File**: `Services/HyperAutoService.cs` — `UploadExcelAsync()`
- **Problem**: After `await fileStream.CopyToAsync(ms)`, `ms.Position` is at the end. `new XLWorkbook(ms)` reads 0 bytes.
- **Fix needed**: Add `ms.Position = 0;` before passing to XLWorkbook.

### B11 — Double Dialog on Delete in ProjectDetails
- **File**: `Components/Pages/Project/ProjectDetails.razor` — `DeleteProject()`
- **Problem**: Code triggers `MudMessageBox` AND separately calls `ShowMessageBox` — user sees two confirmation dialogs.
- **Fix needed**: Remove one, keep only the MudMessageBox pattern.

### B12 — ToTable() Called Twice in AppDbContext
- **File**: `Data/AppDbContext.cs` — `OnModelCreating()`
- **Problem**: Child table mappings (`PROJECT_MILESTONE_DETAILS` etc.) configured in the entity fluent block AND again in standalone calls lower in the method.
- **Fix needed**: Remove the duplicate standalone `.ToTable()` calls (lines ~93-96).

### B13 — Dead Empty Class
- **File**: `Services/ApplicationDbContext.cs`
- **Problem**: `internal class ApplicationDbContext {}` — completely empty, never registered, serves no purpose.
- **Fix needed**: Delete the file.

---

## SECURITY ISSUES

### S1 — Plaintext Passwords in appsettings.json
- **File**: `appsettings.json`
- **Passwords**: `DitDiary#1234567890` (localhost) and `DitDiary#123456789012` (UAT)
- **Risk**: Committed to git. Anyone with repo access can hit the Oracle DB directly.
- **Fix needed**: Move to environment variables or user secrets. Remove from appsettings.json.

### S2 — Empty LiveConn String
- **File**: `appsettings.json` — `"LiveConn": ""`
- **Risk**: If production ever switches to `LiveConn`, app throws at startup with a cryptic Oracle error.
- **Fix needed**: Add valid connection string or remove the key.

### S3 — No Authentication or Authorization
- **Problem**: Zero auth anywhere. No login page, no `[Authorize]`, no role checks.
- **Risk**: Any user on the network can access all data and perform all CRUD operations.

### S4 — Unsafe object Entity in TeamManagementService
- **File**: `Services/TeamManagementService.cs` — `AddEntityAsync(object entity)`, `UpdateEntityAsync`, `DeleteEntityAsync`
- **Problem**: EF Core receives `object` type. EF Core cannot determine the entity type reliably. Can cause wrong table targeting or silent no-ops.
- **Fix needed**: Use generic `<T>` where T : class.

### S5 — Raw SQL String Concatenation in AuditService
- **File**: `Services/AuditService.cs`
- **Problem**: Dapper queries built with string interpolation/concatenation. Potential SQL injection if any user-controlled value is passed.
- **Fix needed**: Use parameterized queries with Dapper's `@param` syntax.

### S6 — Document BLOB with No Validation
- **File**: `Models/Entities/Document.cs` — `FileContent` byte[]
- **Problem**: No file size limit, no MIME type check before storing to Oracle BLOB.
- **Risk**: Malicious files stored, or large files crash the 10MB SignalR limit.

---

## MISSING ERROR HANDLING

### E1 — No try/catch on ProjectMasterService Save Operations
- Insert/Update for Projects, Milestones, Issues, Resources, Documents have no error handling.
- User sees a Blazor crash screen on DB error.

### E2 — SocialMediaService.GetAllPostsAsync() Not Guarded
- If Oracle is down, the page crashes. No fallback empty list.

### E3 — No Validation Before Excel Import
- No check for empty file, wrong extension, or malformed worksheet before calling ClosedXML.
- Leads to unhandled exceptions surfaced as Blazor errors.

### E4 — ProjectEntryDialog Tab Navigation With Unsaved Data
- Switching tabs doesn't warn user about unsaved data on current tab.
- Tab 0/1/2 all call the same save function — unclear if all three save or just one does.

### E5 — AuditService ADO.NET Connection Leak (see B8)
- On exception, manual connection may not be closed.

### E6 — HomeDashboard Has No Loading State
- No `_isLoading` guard. Page renders with stale/fake hardcoded data immediately.
