using ClosedXML.Excel;
using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class SmsService : ISmsService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<SmsService> _logger;

        public SmsService(AppDbContext context, ILogger<SmsService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<SmsExpenditure>> GetSmsExpendituresAsync()
        {
            try
            {
                return await _context.SmsExpenditures.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching SMS expenditures.");
                return new List<SmsExpenditure>();
            }
        }

        public IEnumerable<SmsExpenditure> FilterSmsData(List<SmsExpenditure> data, string yearFilter, string monthFilter)
        {
            return data.Where(x =>
                x.YEAR_VAL.ToString() == yearFilter &&
                (monthFilter == "All" || x.MONTH_NAME == monthFilter));
        }

        public SmsDashboardStats GetDashboardStats(List<SmsExpenditure> data, string yearFilter, string viewType)
        {
            var stats = new SmsDashboardStats();
            if (data == null || !data.Any()) return stats;

            var yearOnlyData = data.Where(x => x.YEAR_VAL.ToString() == yearFilter).ToList();

            // Logic to determine grouping label based on viewType
            Func<SmsExpenditure, string> groupSelector = x => viewType switch
            {
                "Quarterly" => GetQuarter(x.MONTH_NAME),
                "Yearly" => x.YEAR_VAL.ToString(),
                _ => x.MONTH_NAME ?? "N/A" // Default to Monthly
            };

            var groupedData = yearOnlyData.GroupBy(groupSelector)
                .Select(g => new {
                    Label = g.Key,
                    Volume = (double)g.Sum(x => x.SMS_SENT ?? 0),
                    Cost = (double)g.Sum(x => x.EXPENDITURE_INCURRED ?? 0),
                    Income = (double)g.Sum(x => x.INCOME_EARNED ?? 0)
                })
                .Where(x => x.Volume > 0 || x.Cost > 0)
                .OrderBy(x => x.Label)
                .ToList();

            // KPI Cards
            stats.TotalVolume = yearOnlyData.Sum(x => x.SMS_SENT ?? 0);
            stats.TotalCost = yearOnlyData.Sum(x => x.EXPENDITURE_INCURRED ?? 0);
            stats.TotalIncome = yearOnlyData.Sum(x => x.INCOME_EARNED ?? 0);
            stats.TotalProfit = yearOnlyData.Where(x => (x.PROFIT_LOSS ?? 0) > 0).Sum(x => x.PROFIT_LOSS ?? 0);
            stats.TotalLoss = Math.Abs(yearOnlyData.Where(x => (x.PROFIT_LOSS ?? 0) < 0).Sum(x => x.PROFIT_LOSS ?? 0));

            // Chart Data
            stats.ExpenditureChartLabels = groupedData.Select(x => x.Label).ToArray();
            stats.ExpenditureChartData = groupedData.Select(x => x.Cost).ToArray();

            stats.VolumeChartLabels = groupedData.Select(x => x.Label).ToArray();
            stats.VolumeChartData = groupedData.Select(x => x.Volume).ToArray();

            stats.IncomeChartLabels = groupedData.Select(x => x.Label).ToArray();
            stats.IncomeChartData = groupedData.Select(x => x.Income).ToArray();

            decimal netBalance = yearOnlyData.Sum(x => x.PROFIT_LOSS ?? 0);

            if (netBalance >= 0)
            {
                stats.TotalProfit = netBalance; // This is now Net Profit
                stats.TotalLoss = 0;
            }
            else
            {
                stats.TotalProfit = 0;
                stats.TotalLoss = Math.Abs(netBalance); // This is now Net Loss
            }

            // Update the Profit vs Loss Distribution Chart to reflect Net values
            stats.ProfitLossChartLabels = new[] { "Net Profit", "Net Loss" };
            stats.ProfitLossChartData = new[] { (double)stats.TotalProfit, (double)stats.TotalLoss };

            return stats;
        }

        // Helper for Quarter grouping
        private string GetQuarter(string? month) => month?.ToLower() switch
        {
            "april" or "may" or "june" => "Q1 (Apr-Jun)",
            "july" or "august" or "september" => "Q2 (Jul-Sep)",
            "october" or "november" or "december" => "Q3 (Oct-Dec)",
            "january" or "february" or "march" => "Q4 (Jan-Mar)",
            _ => "Unknown"
        };

        public byte[] GenerateSmsExcelExport(IEnumerable<SmsExpenditure> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("SMS Expenditure");

            var headers = new[] { "Year", "Month", "SMS Sent", "Expenditure", "Income", "Profit/Loss" };
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = headers[i];
                worksheet.Cell(1, i + 1).Style.Font.Bold = true;
            }

            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cell(row, 1).Value = item.YEAR_VAL;
                worksheet.Cell(row, 2).Value = item.MONTH_NAME;
                worksheet.Cell(row, 3).Value = item.SMS_SENT;
                worksheet.Cell(row, 4).Value = item.EXPENDITURE_INCURRED;
                worksheet.Cell(row, 5).Value = item.INCOME_EARNED;
                worksheet.Cell(row, 6).Value = item.PROFIT_LOSS;
                row++;
            }

            worksheet.Columns().AdjustToContents();
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
        public byte[] GenerateSmsSampleExcel()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Sample SMS Data");

            // Define Headers
            var headers = new[] { "YEAR_VAL", "MONTH_NAME", "SMS_SENT", "EXPENDITURE_INCURRED", "INCOME_EARNED", "PROFIT_LOSS" };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightBlue;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // Expanded Sample Data (10 Rows)
            var sampleData = new List<object[]>
    {
        new object[] { 2025, "April", 500000, 60000.00, 75000.00, 15000.00 },
        new object[] { 2025, "May", 450000, 55000.00, 70000.00, 15000.00 },
        new object[] { 2025, "June", 600000, 72000.00, 65000.00, -7000.00 }, // Example of a loss
        new object[] { 2025, "July", 520000, 62000.00, 80000.00, 18000.00 },
        new object[] { 2025, "August", 480000, 58000.00, 72000.00, 14000.00 },
        new object[] { 2025, "September", 550000, 66000.00, 78000.00, 12000.00 },
        new object[] { 2025, "October", 510000, 61000.00, 74000.00, 13000.00 },
        new object[] { 2025, "November", 490000, 59000.00, 68000.00, 9000.00 },
        new object[] { 2025, "December", 700000, 84000.00, 95000.00, 11000.00 },
        new object[] { 2026, "January", 530000, 63000.00, 77000.00, 14000.00 }
    };

            int currentRow = 2;
            foreach (var rowValues in sampleData)
            {
                for (int i = 0; i < rowValues.Length; i++)
                {
                    worksheet.Cell(currentRow, i + 1).Value = rowValues[i]?.ToString() ?? string.Empty;
                }
                currentRow++;
            }

            worksheet.Columns().AdjustToContents();
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
        public async Task<(int SuccessCount, string ErrorMessage)> UploadSmsExcelAsync(Stream fileStream)
        {
            try
            {
                using var memoryStream = new MemoryStream();
                await fileStream.CopyToAsync(memoryStream);
                memoryStream.Position = 0;

                using var workbook = new XLWorkbook(memoryStream);
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1);
                var newRecords = new List<SmsExpenditure>();

                foreach (var row in rows)
                {
                    newRecords.Add(new SmsExpenditure
                    {
                        YEAR_VAL = row.Cell(1).GetValue<int>(),
                        MONTH_NAME = row.Cell(2).GetValue<string>(),
                        SMS_SENT = row.Cell(3).GetValue<long>(),
                        EXPENDITURE_INCURRED = row.Cell(4).GetValue<decimal>(),
                        INCOME_EARNED = row.Cell(5).GetValue<decimal>(),
                        PROFIT_LOSS = row.Cell(6).GetValue<decimal>()
                    });
                }

                _context.SmsExpenditures.AddRange(newRecords);
                int count = await _context.SaveChangesAsync();
                return (count, string.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SMS Excel upload failed.");
                return (0, ex.Message);
            }
        }
        // Services/SmsService.cs
        public SmsDashboardStats GetDashboardStats(List<SmsExpenditure> data, string yearFilter, string viewType, string monthFilter)
        {
            var stats = new SmsDashboardStats();
            if (data == null || !data.Any()) return stats;

            // 1. Initial Year Filter
            var filteredData = data.Where(x => x.YEAR_VAL.ToString() == yearFilter).ToList();

            // 2. Apply Month Filter if in Monthly View and a specific month is selected
            if (viewType == "Monthly" && !string.IsNullOrEmpty(monthFilter) && monthFilter != "All")
            {
                filteredData = filteredData
                    .Where(x => x.MONTH_NAME != null && x.MONTH_NAME.Equals(monthFilter, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // 3. Grouping Logic for Charts
            Func<SmsExpenditure, string> groupSelector = x => viewType switch
            {
                "Quarterly" => GetQuarter(x.MONTH_NAME),
                "Yearly" => x.YEAR_VAL.ToString(),
                _ => x.MONTH_NAME ?? "N/A"
            };

            var groupedData = filteredData.GroupBy(groupSelector)
                .Select(g => new {
                    Label = g.Key,
                    Volume = (double)g.Sum(x => x.SMS_SENT ?? 0),
                    Cost = (double)g.Sum(x => x.EXPENDITURE_INCURRED ?? 0),
                    Income = (double)g.Sum(x => x.INCOME_EARNED ?? 0)
                })
                .Where(x => x.Volume > 0 || x.Cost > 0)
                .OrderBy(x => x.Label)
                .ToList();

            // 4. KPI Calculations (Net Profit/Loss)
            stats.TotalVolume = filteredData.Sum(x => x.SMS_SENT ?? 0);
            stats.TotalCost = filteredData.Sum(x => x.EXPENDITURE_INCURRED ?? 0);
            stats.TotalIncome = filteredData.Sum(x => x.INCOME_EARNED ?? 0);

            // Calculate Net Balance
            decimal netBalance = filteredData.Sum(x => x.PROFIT_LOSS ?? 0);
            if (netBalance >= 0)
            {
                stats.TotalProfit = netBalance; // Net Profit
                stats.TotalLoss = 0;
            }
            else
            {
                stats.TotalProfit = 0;
                stats.TotalLoss = Math.Abs(netBalance); // Net Loss
            }

            // 5. Map Chart Data
            stats.ExpenditureChartLabels = groupedData.Select(x => x.Label).ToArray();
            stats.ExpenditureChartData = groupedData.Select(x => x.Cost).ToArray();
            stats.VolumeChartLabels = groupedData.Select(x => x.Label).ToArray();
            stats.VolumeChartData = groupedData.Select(x => x.Volume).ToArray();

            // Updated Chart Labels to reflect Net logic
            stats.ProfitLossChartLabels = new[] { "Net Profit", "Net Loss" };
            stats.ProfitLossChartData = new[] { (double)stats.TotalProfit, (double)stats.TotalLoss };

            return stats;
        }
    }
}