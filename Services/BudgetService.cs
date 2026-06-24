using ClosedXML.Excel;
using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Helpers;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class BudgetService : IBudgetService
    {
        private readonly AppDbContext _context;

        public BudgetService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<BudgetUtilization>> GetBudgetUtilizationsAsync()
        {
            return await _context.BudgetUtilizations.AsNoTracking().ToListAsync();
        }

        public async Task AddBudgetAsync(BudgetUtilization item)
        {
            _context.BudgetUtilizations.Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBudgetAsync(BudgetUtilization item)
        {
            _context.BudgetUtilizations.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task<int> UploadBudgetExcelAsync(Stream fileStream)
        {
            try
            {
                using var ms = new MemoryStream();
                await fileStream.CopyToAsync(ms);
                ms.Position = 0;

                using var workbook = new XLWorkbook(ms);
                var worksheet = workbook.Worksheet(1);
                var range = worksheet.RangeUsed();
                if (range == null) return 0;

                var rows = range.RowsUsed().Skip(1);
                var newEntries = new List<BudgetUtilization>();

                foreach (var row in rows)
                {
                    decimal? GetDecimal(int col) =>
                        decimal.TryParse(row.Cell(col).GetValue<string>(), out var val) ? val : null;

                    var fresh = GetDecimal(5);
                    var spill = GetDecimal(6);
                    var actual = GetDecimal(7);

                    var entry = new BudgetUtilization
                    {
                        FINANCIAL_YEAR = row.Cell(1).GetValue<string>(),
                        MONTH = row.Cell(2).GetValue<string>(),
                        VERTICAL = row.Cell(3).GetValue<string>(),
                        PROJECT_NAME = row.Cell(4).GetValue<string>(),
                        FRESH_BUDGET = fresh,
                        SPILL_OVER_BUDGET = spill,
                        ACTUAL_BUDGET = actual,
                        BUDGET_UTILIZATION_VAL = actual,
                        BUDGET_TYPE = row.Cell(8).GetValue<string>() ?? "Capital",
                        TOTAL_BUDGET_ALLOCATED = (fresh ?? 0) + (spill ?? 0)
                    };

                    newEntries.Add(entry);
                }

                if (newEntries.Any())
                {
                    await _context.BudgetUtilizations.AddRangeAsync(newEntries);
                    return await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excel Upload Error: {ex.Message}");
                throw;
            }

            return 0;
        }

        public IEnumerable<BudgetUtilization> GetFilteredList(List<BudgetUtilization> allData, string budgetType, string fy, string month, string quarter, BudgetUtilization addingItem)
        {
            var qMonths = GetMonthsForQuarter(quarter);

            return allData
                .Where(x => x.BUDGET_TYPE == budgetType)
                .Where(x => x.S_NO != 0 || x == addingItem)
                .Where(x => fy == "All" || x.FINANCIAL_YEAR == fy)
                .Where(x => month == "All" || x.MONTH == month)
                .Where(x => quarter == "All" || qMonths.Contains(x.MONTH))
                .OrderBy(x => x.S_NO);
        }

        public BudgetDashboardStats GetDashboardStats(List<BudgetUtilization> allData, string view, string fy, string month, string quarter)
        {
            var stats = new BudgetDashboardStats();
            var filtered = GetFilteredList(allData, view, fy, month, quarter, null).ToList();

            stats.DistinctFY = allData.Select(x => x.FINANCIAL_YEAR).Distinct().Where(x => !string.IsNullOrEmpty(x)).OrderByDescending(x => x).ToList();
            stats.DistinctVerticals = allData.Select(x => x.VERTICAL).Distinct().Where(x => !string.IsNullOrEmpty(x)).OrderBy(x => x).ToList();

            stats.TotalUtilized = filtered.Sum(x => x.ACTUAL_BUDGET ?? 0);
            stats.TotalFresh = filtered.Sum(x => x.FRESH_BUDGET ?? 0);
            stats.TotalSpillover = filtered.Sum(x => x.SPILL_OVER_BUDGET ?? 0);

            // Logic: For Capital, Total Allotted is forced to be Fresh + Spill-over for mathematical integrity.
            if (view == "Capital")
            {
                stats.TotalAllotted = stats.TotalFresh + stats.TotalSpillover;
            }
            else
            {
                stats.TotalAllotted = filtered.Sum(x => x.TOTAL_BUDGET_ALLOCATED ?? 0);
            }

            var groups = filtered.GroupBy(x => x.VERTICAL ?? "Other")
                .Select(g => new { Label = g.Key, Value = (double)g.Sum(x => x.ACTUAL_BUDGET ?? 0) })
                .Where(x => x.Value > 0).ToList();

            stats.PieLabels = groups.Select(x => x.Label).ToArray();
            stats.PieData = groups.Select(x => x.Value).ToArray();

            return stats;
        }

        public decimal CalculateQuarterlyTotal(List<BudgetUtilization> allData, string category, string quarter, string view, string fy)
        {
            var months = GetMonthsForQuarter(quarter);
            var filtered = allData.Where(x => x.BUDGET_TYPE == view && (fy == "All" || x.FINANCIAL_YEAR == fy) && months.Contains(x.MONTH));

            return category switch
            {
                // Logic: Use Fresh + Spill for Capital view Total calculation
                "Total" => view == "Capital"
                            ? filtered.Sum(x => (x.FRESH_BUDGET ?? 0) + (x.SPILL_OVER_BUDGET ?? 0))
                            : filtered.Sum(x => x.TOTAL_BUDGET_ALLOCATED ?? 0),
                "Fresh" => filtered.Sum(x => x.FRESH_BUDGET ?? 0),
                "Spill" => filtered.Sum(x => x.SPILL_OVER_BUDGET ?? 0),
                "Actual" => filtered.Sum(x => x.ACTUAL_BUDGET ?? 0),
                _ => 0
            };
        }

        private string[] GetMonthsForQuarter(string q) => q switch
        {
            "Q1" => new[] { "April", "May", "June" },
            "Q2" => new[] { "July", "August", "September" },
            "Q3" => new[] { "October", "November", "December" },
            "Q4" => new[] { "January", "February", "March" },
            _ => Array.Empty<string>()
        };

        public byte[] GenerateSampleExcel()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Budget Template");

            string[] headers = {
        "Financial Year", "Month", "Vertical", "Project Name",
        "Fresh Budget", "Spill Over Budget", "Actual Budget",
        "Budget Type", "Section"
    };

            // ... [Header styling code remains the same] ...

            var data = new List<object[]>
    {
        // Updated Financial Year format to 2025-26
        new object[] { "2025-26", "April", "DIT", "Example Project", 10, 5, 15, "Capital", "Inhouse Software" },
        new object[] { "2025-26", "November", "DIT", "Branch Automation", 3.5, 2, 12, "Capital", "APIM" },
        new object[] { "2025-26", "November", "DIT", "Automated Reconciliation", 0.95, 8.2, 2.2, "Capital", "ADC" },
        new object[] { "2025-26", "September", "DIT", "Branch Automation", 8.5, 193.17, 11.5, "Revenue", "SCripting" },
        new object[] { "2025-26", "September", "DIT", "ATM Switch", 0, 7.08, 3.08, "Capital", "Network" },
        new object[] { "2025-26", "September", "DIT", "Mobile banking (UPI Additional switch)", 0.5, 1.34, 1.84, "Capital", "Devsecops" },
        new object[] { "2025-26", "November", "DIT", "Cash Management System", 1.2, 15.4, 4.2, "Revenue", "ATM" },
        new object[] { "2025-26", "December", "DIT", "Branch Automation", 10, 193.17, 21.5, "Capital", "It security" }
    };

            for (int r = 0; r < data.Count; r++)
            {
                for (int c = 0; c < headers.Length; c++)
                {
                    worksheet.Cell(r + 2, c + 1).Value = data[r][c]?.ToString();
                }
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
        // Services/BudgetService.cs
        // Services/BudgetService.cs

        public byte[] ExportToExcel(List<BudgetUtilization> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Budget Details");

            // Determine the type from the first record to adjust headers
            string budgetType = data.FirstOrDefault()?.BUDGET_TYPE ?? "Budget";

            // 1. Define Headers dynamically
            List<string> headers = new() { "FY", "Month", "Section", "Project Name" };

            if (budgetType == "Capital")
            {
                headers.AddRange(new[] { "Fresh Budget", "Spillover" });
            }

            headers.AddRange(new[] { "Total Allotted", "Utilized", "Type", "Util < 50%" });

            // Populate Headers
            for (int i = 0; i < headers.Count; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F2F2F2");
            }

            // 2. Populate Data Rows
            for (int r = 0; r < data.Count; r++)
            {
                var item = data[r];
                int col = 1;

                worksheet.Cell(r + 2, col++).Value = item.FINANCIAL_YEAR;
                worksheet.Cell(r + 2, col++).Value = item.MONTH;
                worksheet.Cell(r + 2, col++).Value = item.SECTION;
                worksheet.Cell(r + 2, col++).Value = item.PROJECT_NAME;

                if (budgetType == "Capital")
                {
                    worksheet.Cell(r + 2, col++).Value = item.FRESH_BUDGET ?? 0;
                    worksheet.Cell(r + 2, col++).Value = item.SPILL_OVER_BUDGET ?? 0;
                }

                decimal totalAllotted = (item.FRESH_BUDGET ?? 0) + (item.SPILL_OVER_BUDGET ?? 0);
                decimal utilized = item.ACTUAL_BUDGET ?? 0;

                worksheet.Cell(r + 2, col++).Value = totalAllotted;
                worksheet.Cell(r + 2, col++).Value = utilized;
                worksheet.Cell(r + 2, col++).Value = item.BUDGET_TYPE;

                // Logic for "Util < 50%"
                bool isLowUtilization = totalAllotted > 0 && (utilized < (totalAllotted * 0.5m));
                worksheet.Cell(r + 2, col).Value = isLowUtilization ? "Yes" : "No";
                if (isLowUtilization) worksheet.Cell(r + 2, col).Style.Font.FontColor = XLColor.Red;
            }

            worksheet.Columns().AdjustToContents();

            // 3. Fix: Create the missing MemoryStream
            using var memoryStream = new MemoryStream();
            workbook.SaveAs(memoryStream);
            return memoryStream.ToArray();
        }
    }
}