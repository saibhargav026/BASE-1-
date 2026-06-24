using ClosedXML.Excel;
using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class AppInventoryService : IAppInventoryService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AppInventoryService> _logger;

        public AppInventoryService(AppDbContext context, ILogger<AppInventoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ApplicationInventory>> GetApplicationInventoriesAsync()
        {
            try
            {
                return await _context.ApplicationInventories.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching application inventory.");
                return new List<ApplicationInventory>();
            }
        }

        public IEnumerable<ApplicationInventory> FilterApps(List<ApplicationInventory> data, string critFilter, string hostFilter)
        {
            return data.Where(x =>
                (critFilter == "All" || x.CRITICALITY == critFilter) &&
                (hostFilter == "All" || x.HOSTING_TYPE == hostFilter));
        }

        public AppDashboardStats GetDashboardStats(List<ApplicationInventory> data)
        {
            var stats = new AppDashboardStats();
            if (data == null || !data.Any()) return stats;

            // 1. Dropdown extractions
            stats.DistinctCriticalities = data.Select(x => x.CRITICALITY).Distinct().Where(x => !string.IsNullOrEmpty(x)).OrderBy(x => x).ToList();
            stats.DistinctHostingTypes = data.Select(x => x.HOSTING_TYPE).Distinct().Where(x => !string.IsNullOrEmpty(x)).OrderBy(x => x).ToList();

            // 2. Criticality Distribution Chart
            var critGroups = data.GroupBy(x => x.CRITICALITY ?? "N/A")
                                .Select(g => new { Label = g.Key, Value = (double)g.Count() })
                                .ToList();
            stats.CriticalityLabels = critGroups.Select(x => x.Label).ToArray();
            stats.CriticalityData = critGroups.Select(x => x.Value).ToArray();

            // 3. Hosting Distribution Chart
            var hostGroups = data.GroupBy(x => x.HOSTING_TYPE ?? "N/A")
                                .Select(g => new { Label = g.Key, Value = (double)g.Count() })
                                .ToList();
            stats.HostingLabels = hostGroups.Select(x => x.Label).ToArray();
            stats.HostingData = hostGroups.Select(x => x.Value).ToArray();

            return stats;
        }

        public byte[] GenerateAppExcelExport(IEnumerable<ApplicationInventory> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("App Inventory");
            var headers = new[] { "App Name", "Criticality", "Hosting", "Uptime", "Avg CPU %" };

            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = headers[i];
                worksheet.Cell(1, i + 1).Style.Font.Bold = true;
            }

            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cell(row, 1).Value = item.APPLICATION_NAME;
                worksheet.Cell(row, 2).Value = item.CRITICALITY;
                worksheet.Cell(row, 3).Value = item.HOSTING_TYPE;
                worksheet.Cell(row, 4).Value = item.UPTIME_CATEGORY;
                worksheet.Cell(row, 5).Value = item.AVG_CPU_UTILIZATION_PCT;
                row++;
            }

            worksheet.Columns().AdjustToContents();
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
