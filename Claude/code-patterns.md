# Code Patterns & Conventions — DIT DIARY PORTAL

> Before giving ANY fix or feature, re-read the relevant service file, entity file, and razor page.
> Check backend logic, frontend binding, and DB column names — no assumptions.

---

## Production Rules (Non-Negotiable)

1. Never break existing functionality
2. Always give complete, ready-to-use code — no TODOs, no placeholders
3. Match the exact coding style, naming conventions already in each file
4. Never change DB column names or table names
5. For every fix: state exact file, function name, line numbers — then give full updated code
6. If a change touches multiple files, give all of them together
7. Never change any production code file without explicit user instruction
8. Check the code logic and flow twice — no assumptions on anything

---

## Service Layer Pattern

```csharp
// Interface (Interfaces/IXxxService.cs)
public interface IXxxService
{
    Task<List<XxxEntity>> GetAllAsync();
    XxxDashboardStats GetDashboardStats(List<XxxEntity> data);
    // ...
}

// Implementation (Services/XxxService.cs)
public class XxxService : IXxxService
{
    private readonly AppDbContext _context;
    private readonly ILogger<XxxService> _logger;

    public XxxService(AppDbContext context, ILogger<XxxService> logger) { ... }
}
```

---

## Razor Page Pattern

```razor
@page "/module/details"
@rendermode InteractiveServer
@inject IXxxService XxxService
@inject ISnackbar Snackbar

@code {
    private List<XxxEntity> _allData = new();
    private bool _isLoading = true;

    protected override async Task OnInitializedAsync()
    {
        _allData = await XxxService.GetAllAsync();
        _isLoading = false;
    }
}
```

---

## MudBlazor Components Used

| Use Case | Component |
|----------|-----------|
| Data table | `MudDataGrid` |
| Charts | `MudChart` (Donut, Bar, Line) |
| Dialogs | `MudDialog` via `IDialogService.ShowAsync<TDialog>()` |
| Notifications | `ISnackbar.Add(msg, Severity.Success/Error/Warning)` |
| Confirm dialog | `IDialogService.ShowMessageBox()` |
| File upload | `MudFileUpload` → `IBrowserFile.OpenReadStream(maxSize)` |
| Loading | `MudProgressCircular` or `MudSkeleton` |

---

## Excel Export Pattern (Service Layer)

```csharp
public byte[] GenerateXxxExcelExport(IEnumerable<XxxEntity> data)
{
    using var workbook = new XLWorkbook();
    var worksheet = workbook.Worksheets.Add("Sheet Name");
    var headers = new[] { "Col1", "Col2" };
    for (int i = 0; i < headers.Length; i++)
    {
        worksheet.Cell(1, i + 1).Value = headers[i];
        worksheet.Cell(1, i + 1).Style.Font.Bold = true;
    }
    int row = 2;
    foreach (var item in data) { /* fill cells */ row++; }
    worksheet.Columns().AdjustToContents();
    using var stream = new MemoryStream();
    workbook.SaveAs(stream);
    return stream.ToArray();
}
```

## Excel Download Pattern (Razor Page)

```razor
@inject IJSRuntime JS

// In @code:
private async Task DownloadExcel()
{
    var bytes = XxxService.GenerateXxxExcelExport(_allData);
    var base64 = Convert.ToBase64String(bytes);
    await JS.InvokeVoidAsync("downloadFileFromBase64", base64, "filename.xlsx",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
}
```

## Excel Upload Pattern (CORRECT — Always Follow This)

```csharp
public async Task<(int SuccessCount, string ErrorMessage)> UploadXxxExcelAsync(Stream fileStream)
{
    try
    {
        using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms);
        ms.Position = 0; // REQUIRED — Blazor streams are not seekable
        using var workbook = new XLWorkbook(ms);
        var rows = workbook.Worksheet(1).RangeUsed().RowsUsed().Skip(1);
        var list = new List<XxxEntity>();
        foreach (var row in rows)
        {
            string GetVal(int c) => row.Cell(c).Value.ToString().Trim();
            list.Add(new XxxEntity { Field = GetVal(1) });
        }
        _context.XxxEntities.AddRange(list);
        int count = await _context.SaveChangesAsync();
        return (count, "");
    }
    catch (Exception ex) { return (0, ex.Message); }
}
```

---

## EF Core Patterns

### Read-Only Query
```csharp
return await _context.XxxEntities.AsNoTracking().ToListAsync();
```

### Insert with Oracle Trigger Code
```csharp
_context.ProjectsMaster.Add(project);
await _context.SaveChangesAsync();
await _context.Entry(project).ReloadAsync(); // Gets Oracle-generated ProjectCode
```

### Update (Avoid Tracking Collision)
```csharp
var local = _context.ProjectsMaster.Local.FirstOrDefault(e => e.ProjectId == project.ProjectId);
if (local != null) _context.Entry(local).State = EntityState.Detached;
_context.Update(project);
await _context.SaveChangesAsync();
```

### Transaction for Cascade Delete
```csharp
using var transaction = await _context.Database.BeginTransactionAsync();
try
{
    _context.ProjectMilestones.RemoveRange(milestones);
    _context.ProjectIssues.RemoveRange(issues);
    _context.ProjectsMaster.Remove(project);
    await _context.SaveChangesAsync();
    await transaction.CommitAsync();
}
catch { await transaction.RollbackAsync(); throw; }
```

---

## Naming Conventions

- Entity properties: ALL_CAPS_SNAKE (matches Oracle columns): `PROJECT_NAME`, `START_DATE`
- C# properties on new entities: PascalCase: `ProjectName`, `StartDate`  
  (Older/legacy entities still use ALL_CAPS)
- Service methods: `GetXxxAsync()`, `FilterXxx()`, `GetDashboardStats()`, `GenerateXxxExcelExport()`, `UploadXxxExcelAsync()`
- Razor variables: `_camelCase` prefix for private fields, `_isLoading`, `_allData`, `_searchQuery`

---

## ProjectEntryDialog.razor — Tab Logic (7 Tabs)

| Tab Index | Tab Name | Save Function Called |
|-----------|----------|---------------------|
| 0 | General Info | `SaveProjectGeneralAsync()` |
| 1 | Ownership | `SaveProjectGeneralAsync()` |
| 2 | Financials | `SaveProjectGeneralAsync()` |
| 3 | Milestones | Saves `_milestoneList` |
| 4 | Issues | Saves `_issueList` |
| 5 | Resources | Saves `_resourceList` |
| 6 | Documents | Saves `_documentList` |

- Tabs 3–6 use batch pattern: user clicks "Add" → item goes to local list → "Save & Next" saves all at once
- In edit mode: `OnInitializedAsync` loads existing child records into the local lists if `ProjectCode != null`

---

## SmsService — Overload Warning

Two `GetDashboardStats` overloads exist (BUG B7):
- 3-param: `GetDashboardStats(data, yearFilter, viewType)` — old, has flawed net profit logic
- 4-param: `GetDashboardStats(data, yearFilter, viewType, monthFilter)` — correct, use this one

Always call the **4-param** version.

---

## AuditService — Raw SQL (Dapper)

Uses `OracleConnection` directly (not EF Core) for RBI audit summary and details queries.
Connection string pulled via `IConfiguration["ConnectionStrings:OracleDb"]`.
All queries should be parameterized — current code has SQL injection risk (S5).
