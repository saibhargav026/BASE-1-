using ClosedXML.Excel;
using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class HyperAutoService : IHyperAutoService
    {
        private readonly AppDbContext _context;

        public HyperAutoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProcessDetail>> GetAllProcessesAsync()
        {
            // Fetching all 42 processes from the HYPER_AUTOMATION_DETAILS table
            return await _context.HyperAutomationDetails
                .OrderBy(x => x.S_NO)
                .ToListAsync();
        }

        public HyperAutoDashboardStats GetDashboardStats(List<ProcessDetail> data)
        {
            var stats = new HyperAutoDashboardStats();

            if (data == null || !data.Any())
                return stats;

            stats.TotalProcesses = data.Count;
            stats.TotalManhoursSaved = data.Sum(x => x.MANHOURS_SAVED ?? 0);

            // Grouping by Department to show which verticals are automating the most
            var deptGroups = data
                .Where(x => !string.IsNullOrEmpty(x.DEPARTMENT))
                .GroupBy(x => x.DEPARTMENT)
                .Select(g => new { Dept = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10) // Top 10 departments for the chart
                .ToList();

            stats.DeptWiseData = deptGroups.Select(x => (double)x.Count).ToArray();
            stats.DeptLabels = deptGroups.Select(x => x.Dept).ToArray();

            return stats;
        }
        public byte[] GenerateSampleExcel()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Sample Template");

            // Header structure for Hyperautomation
            var headers = new[] {
        "PROCESS_NAME", "DEPARTMENT", "PURPOSE", "MANHOURS_SAVED", "FINANCIAL_YEAR"
    };

            // Style the headers
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightBlue;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // Adding the last 5 records from your repository as samples
            var sampleData = new List<object[]>
    {
        new object[] { "90 Days Server Reboot Report", "ITSEC - DIT", "Fetching details of servers pending for reboot over 90 days from KACE portal and providing daily data.", 500, "2025-26" },
        new object[] { "Branch Pendency data – MCV process", "MCV", "Accessing SFTP of MCV to generate branch-wise pendency reports and sharing consolidated reports.", 450, "2025-26" },
        new object[] { "Finacle 40 menu invocation", "DIT", "Automating the invocation of 40+ menus in Finacle Frontend to check functionality daily.", 300, "2025-26" },
        new object[] { "Ethic Daily Report", "DIT - Ethic", "Accessing Ethic database to generate and email 20 different daily reports to stakeholders.", 600, "2025-26" },
        new object[] { "CPGRAM Ticket data extraction", "Operations", "Extracting ticket data from multiple fields in CPGRAM portal into Excel automatically.", 750, "2025-26" }
    };

            int currentRow = 2;
            foreach (var rowValues in sampleData)
            {
                for (int i = 0; i < rowValues.Length; i++)
                {
                    worksheet.Cell(currentRow, i + 1).Value = rowValues[i]?.ToString() ?? "";
                }
                currentRow++;
            }

            // Auto-fit columns and enable text wrap for the Purpose column
            worksheet.Columns().AdjustToContents();
            worksheet.Column(3).Style.Alignment.WrapText = true;
            worksheet.Column(3).Width = 50;

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<(int SuccessCount, string ErrorMessage)> UploadExcelAsync(Stream fileStream)
        {
            try
            {
                using var ms = new MemoryStream();
                await fileStream.CopyToAsync(ms);
                using var workbook = new XLWorkbook(ms);
                var rows = workbook.Worksheet(1).RangeUsed().RowsUsed().Skip(1);
                var list = new List<ProcessDetail>();

                foreach (var row in rows)
                {
                    list.Add(new ProcessDetail
                    {
                        PROCESS_NAME = row.Cell(1).Value.ToString().Trim(),
                        DEPARTMENT = row.Cell(2).Value.ToString().Trim(),
                        PURPOSE = row.Cell(3).Value.ToString().Trim(),
                        MANHOURS_SAVED = decimal.TryParse(row.Cell(4).Value.ToString(), out var res) ? res : 0,
                        FINANCIAL_YEAR = row.Cell(5).Value.ToString().Trim()
                    });
                }
                _context.HyperAutomationDetails.AddRange(list);
                int count = await _context.SaveChangesAsync();
                return (count, "");
            }
            catch (Exception ex) { return (0, ex.Message); }
        }
    }

}