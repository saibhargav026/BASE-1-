using ClosedXML.Excel;
using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class NetworkService : INetworkService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<NetworkService> _logger;

        public NetworkService(AppDbContext context, ILogger<NetworkService> logger)
        {
            _context = context;
            _logger = logger;
        }


        public byte[] GenerateNetworkExcelExport(IEnumerable<NetworkInventory> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Network Inventory");
            var headers = new[] { "Branch", "Region", "Zone", "Primary Provider", "Primary BW", "Secondary Provider", "Secondary BW" };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
            }

            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cell(row, 1).Value = item.BRANCH_NAME;
                worksheet.Cell(row, 2).Value = item.RO_NAME;
                worksheet.Cell(row, 3).Value = item.ZONE_NAME;
                worksheet.Cell(row, 4).Value = item.PRIMARY_LINK;
                worksheet.Cell(row, 5).Value = item.PRIMARY_BANDWIDTH;
                worksheet.Cell(row, 6).Value = item.SECONDARY_LINK;
                worksheet.Cell(row, 7).Value = item.SECONDARY_BANDWIDTH;
                row++;
            }

            worksheet.Columns().AdjustToContents();
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
        public async Task<bool> AddNetworkInventoryAsync(NetworkInventory record)
        {
            _context.NetworkInventories.Add(record);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateNetworkInventoryAsync(NetworkInventory record)
        {
            _context.NetworkInventories.Update(record);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<NetworkInventory>> GetNetworkInventoriesAsync()
        {
            try { return await _context.NetworkInventories.AsNoTracking().ToListAsync(); }
            catch (Exception ex) { _logger.LogError(ex, "Error fetching network inventory."); return new List<NetworkInventory>(); }
        }

        public IEnumerable<NetworkInventory> FilterNetworkData(List<NetworkInventory> data, string zoneFilter, string roFilter)
        {
            return data.Where(x => (zoneFilter == "All" || x.ZONE_NAME == zoneFilter) && (roFilter == "All" || x.RO_NAME == roFilter));
        }

        public NetworkDashboardStats GetDashboardStats(List<NetworkInventory> data)
        {
            var stats = new NetworkDashboardStats();
            if (data == null || !data.Any()) return stats;

            stats.DistinctZones = data.Select(x => x.ZONE_NAME).Distinct().Where(x => !string.IsNullOrEmpty(x)).OrderBy(x => x).ToList();
            stats.DistinctRegions = data.Select(x => x.RO_NAME).Distinct().Where(x => !string.IsNullOrEmpty(x)).OrderBy(x => x).ToList();

            // 1. Branches by Zone (Count)
            var zoneGroups = data.GroupBy(x => x.ZONE_NAME ?? "Unknown")
                .Select(g => new { Label = g.Key, Value = (double)g.Count() }).ToList();
            stats.ZonePieLabels = zoneGroups.Select(x => x.Label).ToArray();
            stats.ZonePieData = zoneGroups.Select(x => x.Value).ToArray();

            // 2. Primary Providers
            var primaryGroups = data
         .Where(x => !string.IsNullOrWhiteSpace(x.PRIMARY_LINK))
         .GroupBy(x => x.PRIMARY_LINK!.Trim().ToUpper()) // Normalizes "Airtel" and "AIRTEL" to "AIRTEL"
         .Select(g => new { Label = g.Key, Value = (double)g.Count() })
         .ToList();
            stats.PrimaryPieLabels = primaryGroups.Select(x => x.Label).ToArray();
            stats.PrimaryPieData = primaryGroups.Select(x => x.Value).ToArray();

            // 2. Secondary Providers (Normalized to Uppercase and filtering placeholders)
            var secondaryGroups = data
                .Where(x => !string.IsNullOrWhiteSpace(x.SECONDARY_LINK) &&
                            x.SECONDARY_LINK.Trim().ToUpper() != "NO LINK" &&
                            x.SECONDARY_LINK.Trim().ToUpper() != "NO SECONDARY")
                .GroupBy(x => x.SECONDARY_LINK!.Trim().ToUpper()) // Merges casing differences
                .Select(g => new { Label = g.Key, Value = (double)g.Count() })
                .ToList();
            stats.SecondaryPieLabels = secondaryGroups.Select(x => x.Label).ToArray();
            stats.SecondaryPieData = secondaryGroups.Select(x => x.Value).ToArray();


            return stats;
        }

        public async Task<(int SuccessCount, string ErrorMessage)> UploadNetworkExcelAsync(Stream fileStream)
        {
            try
            {
                // 1. Create a local MemoryStream buffer
                using var memoryStream = new MemoryStream();

                // 2. Asynchronously copy content (matches Manpower logic)
                await fileStream.CopyToAsync(memoryStream);
                memoryStream.Position = 0; // Reset position for reading

                // 3. Initialize workbook from the local memory buffer
                using var workbook = new XLWorkbook(memoryStream);
                var worksheet = workbook.Worksheet(1);

                // Skip header and map columns starting from Column 1
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1);
                var newRecords = new List<NetworkInventory>();

                foreach (var row in rows)
                {
                    newRecords.Add(new NetworkInventory
                    {
                        // Mapping starts at Cell(1) as Sno was removed from your template
                        BRANCH_NAME = row.Cell(1).GetValue<string>(),
                        SOL_ID = row.Cell(2).GetValue<string>(),
                        IBR_CODE = row.Cell(3).GetValue<string>(),
                        BRANCH_CATEGORY = row.Cell(4).GetValue<string>(),
                        RO_NAME = row.Cell(5).GetValue<string>(),
                        RO_CODE = row.Cell(6).GetValue<string>(),
                        ZONE_NAME = row.Cell(7).GetValue<string>(),
                        ZO_CODE = row.Cell(8).GetValue<string>(),
                        STATE = row.Cell(9).GetValue<string>(),
                        ADDRESS = row.Cell(10).GetValue<string>(),
                        PIN_CODE = row.Cell(11).GetValue<string>(),
                        LAN_IP_ADDRESS_VLAN_100 = row.Cell(12).GetValue<string>(),
                        PRIMARY_LINK = row.Cell(13).GetValue<string>(),
                        PRIMARY_BANDWIDTH = row.Cell(14).GetValue<string>(),
                        PRIMARY_LINK_TYPE_MPLS_LL_4G_VSAT = row.Cell(15).GetValue<string>(),
                        PRIMARY_LINK_ANNUAL_CHARGES = row.Cell(16).GetValue<string>(),
                        PRIMARY_WAN_IP = row.Cell(17).GetValue<string>(),
                        SECONDARY_LINK_AVAILABLE = row.Cell(18).GetValue<string>(),
                        SECONDARY_LINK = row.Cell(19).GetValue<string>(),
                        SECONDARY_BANDWIDTH = row.Cell(20).GetValue<string>(),
                        SECONDARY_LINK_TYPE = row.Cell(21).GetValue<string>(),
                        SECONDARY_LINK_ARC = row.Cell(22).GetValue<string>(),
                        SECONDARY_WAN_IP = row.Cell(23).GetValue<string>(),
                        BRANCH_EMAIL_ADDRESS = row.Cell(24).GetValue<string>(),
                        BRANCH_MOBILE_NUMBER = row.Cell(25).GetValue<string>(),
                        PRIMARY_LINK_CONNECTED_INTERACE = row.Cell(26).GetValue<string>(),
                        SECONDARY_LINK_CONNECTED_INTERFACE = row.Cell(27).GetValue<string>()
                    });
                }

                _context.NetworkInventories.AddRange(newRecords);
                int count = await _context.SaveChangesAsync();
                return (count, string.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Network Excel upload failed.");
                return (0, ex.Message);
            }
        }
        public byte[] GenerateNetworkSampleExcel()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Sample Template");

            // Updated: Removed "SNO" from the header array
            var headers = new[] {
        "BRANCH_NAME", "SOL_ID", "IBR_CODE", "BRANCH_CATEGORY",
        "RO_NAME", "RO_CODE", "ZONE_NAME", "ZO_CODE", "STATE",
        "ADDRESS", "PIN_CODE", "LAN_IP_ADDRESS_VLAN_100", "PRIMARY_LINK",
        "PRIMARY_BANDWIDTH", "PRIMARY_LINK_TYPE_MPLS_LL_4G_VSAT",
        "PRIMARY_LINK_ANNUAL_CHARGES", "PRIMARY_WAN_IP", "SECONDARY_LINK_AVAILABLE",
        "SECONDARY_LINK", "SECONDARY_BANDWIDTH", "SECONDARY_LINK_TYPE",
        "SECONDARY_LINK_ARC", "SECONDARY_WAN_IP", "BRANCH_EMAIL_ADDRESS",
        "BRANCH_MOBILE_NUMBER", "PRIMARY_LINK_CONNECTED_INTERACE",
        "SECONDARY_LINK_CONNECTED_INTERFACE"
    };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightBlue;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // Updated: Removed the first element (SNO) from each object array
            var sampleData = new List<object[]>
    {
        new object[] { "HUBBALLI-VISHWESHWARNAGAR", "29392", "929395", "URBAN", "REGIONAL OFFICE - HUBBALLI", "578151", "FIELD GENERAL MANAGER OFFICE BANGALORE", "564974", "KARNATAKA", "VISHWESWARNAGARMAINRD VISHWAIDENTITYBLDG,NO.1194,ADHYAPAKNAGARHUBLI", "580032", "10.139.188.1", "BSNL", "2 MBPS", "MPLS", "", "10.100.222.125", "AVAILABLE", "TCL", "2 MBPS", "MPLS", "24500", "10.124.211.190", "", "", "GigabitEthernet0/0/0", "GigabitEthernet0/0/1" },
        new object[] { "PEDA AMBADIPUDI", "29391", "829391", "RURAL", "REGIONAL OFFICE - ONGOLE", "578649", "FIELD GENERAL MANAGER OFFICE VIJAYAWADA", "578070", "ANDHRA PRADESH", "RAMAYALAYAMSTREET H.NO.4-114,RAMALAYAMSTREET,PEDAAMBADIPUDPEDAAMBADIPUDI", "523301", "10.144.225.1", "BSNL", "2 MBPS", "MPLS", "", "10.118.14.189", "AVAILABLE", "AIRTEL", "2 MBPS", "MPLS", "20850", "10.201.99.198", "", "", "GigabitEthernet0/0/0", "GigabitEthernet0/0/1" },
        new object[] { "HIREBIDARI", "29372", "929379", "RURAL", "REGIONAL OFFICE - HUBBALLI", "578151", "FIELD GENERAL MANAGER OFFICE BANGALORE", "564974", "KARNATAKA", "MAINROAD, NO.280/D,SUBHASHBCHALAGERIHIREBIDARI", "581115", "10.139.186.1", "BSNL", "2 MBPS", "MPLS", "", "10.100.222.129", "AVAILABLE", "AIRTEL", "2 MBPS", "MPLS", "20850", "10.201.107.186", "", "", "GigabitEthernet0/0/0", "GigabitEthernet0/0/1" }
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
    }
}
