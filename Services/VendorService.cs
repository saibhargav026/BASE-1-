using ClosedXML.Excel;
using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class VendorService : IVendorService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<VendorService> _logger;

        public VendorService(AppDbContext context, ILogger<VendorService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<FmsDetail>> GetFmsDetailsAsync()
        {
            try
            {
                return await _context.FmsDetails.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching FMS details.");
                return new List<FmsDetail>();
            }
        }

        // Change method name to GetAmcAtsAsync
        public async Task<List<AmcAts>> GetAmcAtsAsync()
        {
            try
            {
                // Ensure you are using the correct DbSet name from your AppDbContext
                return await _context.AmcAtsEntries.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching AMC details.");
                return new List<AmcAts>();
            }
        }

        public VendorDashboardStats GetDashboardStats(List<FmsDetail> fms, List<AmcAts> amc, string currentView)
        {
            var stats = new VendorDashboardStats();

            // 1. Totals
            stats.TotalFmsCost = (double)fms.Sum(x => x.COST ?? 0);
            stats.TotalAmcCost = (double)amc.Where(x => x.AMC_ATC == "AMC").Sum(x => x.AMC_ATS_COST ?? 0);
            stats.TotalAtcCost = (double)amc.Where(x => x.AMC_ATC != "AMC").Sum(x => x.AMC_ATS_COST ?? 0);

            // 2. FMS Pie Data
            var fmsGroups = fms.GroupBy(x => x.VENDOR_NAME ?? "Other")
                               .Select(g => new { Label = g.Key, Value = (double)g.Sum(v => v.COST ?? 0) })
                               .Where(x => x.Value > 0).OrderByDescending(x => x.Value).ToList();
            stats.FmsPieLabels = fmsGroups.Select(x => x.Label).ToArray();
            stats.FmsPieData = fmsGroups.Select(x => x.Value).ToArray();

            // 3. AMC Pie Data (Filter by Type == "AMC")
            var amcGroups = amc.Where(x => x.AMC_ATC == "AMC")
                               .GroupBy(x => x.AMC_ATS_VENDOR ?? "Other")
                               .Select(g => new { Label = g.Key, Value = (double)g.Sum(v => v.AMC_ATS_COST ?? 0) })
                               .Where(x => x.Value > 0).OrderByDescending(x => x.Value).ToList();
            stats.AmcPieLabels = amcGroups.Select(x => x.Label).ToArray();
            stats.AmcPieData = amcGroups.Select(x => x.Value).ToArray();

            // 4. ATS Pie Data (Filter by Type != "AMC")
            var atsGroups = amc.Where(x => x.AMC_ATC != "AMC")
                               .GroupBy(x => x.AMC_ATS_VENDOR ?? "Other")
                               .Select(g => new { Label = g.Key, Value = (double)g.Sum(v => v.AMC_ATS_COST ?? 0) })
                               .Where(x => x.Value > 0).OrderByDescending(x => x.Value).ToList();
            stats.AtsPieLabels = atsGroups.Select(x => x.Label).ToArray();
            stats.AtsPieData = atsGroups.Select(x => x.Value).ToArray();

            return stats;
        }

        public IEnumerable<AmcAts> FilterAmcAts(List<AmcAts> entries, string search, string department = "All", string section = "All")
        {
            return entries.Where(x =>
                (string.IsNullOrWhiteSpace(search) ||
                 (x.ITEM_DETAIL?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                 (x.AMC_ATS_VENDOR?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false))
                && (department == "All" || (x.DEPARTMENT != null && x.DEPARTMENT.Equals(department, StringComparison.OrdinalIgnoreCase)))
                && (section == "All" || (x.SECTION != null && x.SECTION.Equals(section, StringComparison.OrdinalIgnoreCase)))
            );
        }
        public byte[] GenerateVendorExcelExport(List<FmsDetail> fms, List<AmcAts> amc, string currentView)
        {
            try
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add(currentView + " Report");

                if (currentView == "FMS")
                {
                    var headers = new[] { "S.No", "Team Name", "Vendor", "Start Date", "End Date", "Cost (Cr)" };
                    for (int i = 0; i < headers.Length; i++) worksheet.Cell(1, i + 1).Value = headers[i];

                    int row = 2;
                    foreach (var item in fms)
                    {
                        worksheet.Cell(row, 1).Value = item.S_NO;
                        worksheet.Cell(row, 2).Value = item.TEAM_NAME;
                        worksheet.Cell(row, 3).Value = item.VENDOR_NAME;
                        worksheet.Cell(row, 4).Value = item.START_DATE;
                        worksheet.Cell(row, 5).Value = item.END_DATE;
                        worksheet.Cell(row, 6).Value = item.COST;
                        worksheet.Cell(row, 6).Style.NumberFormat.Format = "[$₹-439] #,##,##0.00";
                        row++;
                    }
                }
                else
                {
                    var headers = new[] { "S.No", "Item Detail", "Vendor", "AMC/ATC", "Start Date", "Cost (Cr)" };
                    for (int i = 0; i < headers.Length; i++) worksheet.Cell(1, i + 1).Value = headers[i];

                    int row = 2;
                    foreach (var item in amc)
                    {
                        worksheet.Cell(row, 1).Value = item.S_NO;
                        worksheet.Cell(row, 2).Value = item.ITEM_DETAIL;
                        worksheet.Cell(row, 3).Value = item.AMC_ATS_VENDOR;
                        worksheet.Cell(row, 4).Value = item.AMC_ATC;
                        worksheet.Cell(row, 5).Value = item.START_DATE;
                        worksheet.Cell(row, 6).Value = item.AMC_ATS_COST;
                        worksheet.Cell(row, 6).Style.NumberFormat.Format = "[$₹-439] #,##,##0.00";
                        row++;
                    }
                }

                worksheet.Columns().AdjustToContents();
                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Excel export failed for Vendor Contracts.");
                return Array.Empty<byte>();
            }
        }
    }
}
