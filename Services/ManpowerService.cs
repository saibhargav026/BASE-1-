using ClosedXML.Excel;
using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class ManpowerService : IManpowerService
    {
        private readonly AppDbContext _context;
        public ManpowerService(AppDbContext context) => _context = context;

        public async Task<List<ManpowerDetail>> GetAllStaffAsync()
        {
            return await _context.Set<ManpowerDetail>().AsNoTracking().ToListAsync();
        }

        public ManpowerDashboardStats GetDashboardStats(List<ManpowerDetail> data)
        {
            // 1. Total IT Officers: SPCL_OFFICER_DESC = 'INFORMATION TECHNOLOGY OFFICER'
            var itOfficers = data.Where(x =>
                x.SPCL_OFFICER_DESC == "INFORMATION TECHNOLOGY OFFICER").ToList();

            // 2. Total Generalist Officers: Location = '500014' AND SPCL_OFFICER_DESC = 'Not Specialist'
            var generalists = data.Where(x =>
                x.LOCATION == "500014" && x.SPCL_OFFICER_DESC == "Not Specialist").ToList();

            // 3. Total Count: Combination of both queries (Union)
            var allFilteredStaff = itOfficers.Concat(generalists).Distinct().ToList();

            var stats = new ManpowerDashboardStats
            {
                TotalStaff = allFilteredStaff.Count,
                ITOfficerCount = itOfficers.Count,
                GeneralistCount = generalists.Count,
                SpecialistDistData = new double[] { itOfficers.Count, generalists.Count },
                SpecialistDistLabels = new[] { "IT Officers", "Generalists" }
            };

            // Calculate Scale distribution (1 to 8) for these specific groups
            for (int i = 1; i <= 8; i++)
            {
                string targetScale = $"SCALE {i} OFFICER";

                stats.ScaleITData[i - 1] = itOfficers.Count(x =>
                    x.SCALE_DESC != null && x.SCALE_DESC.Trim().ToUpper() == targetScale);

                stats.ScaleGeneralistData[i - 1] = generalists.Count(x =>
                    x.SCALE_DESC != null && x.SCALE_DESC.Trim().ToUpper() == targetScale);
            }

            return stats;
        }

        public IEnumerable<ManpowerDetail> FilterStaff(List<ManpowerDetail> data, string search, string zone, string dept, string scale)
        {
            // Note: Page-level filtering is now handled in the component's FilteredItems property
            return data;
        }

        public byte[] GenerateManpowerExcel(IEnumerable<ManpowerDetail> data)
        {
            using (var workbook = new XLWorkbook()) // Create a new workbook
            {
                var worksheet = workbook.Worksheets.Add("Staff Information"); // Add a sheet

                // Add Headers
                worksheet.Cell(1, 1).Value = "PF NO";
                worksheet.Cell(1, 2).Value = "Name";
                worksheet.Cell(1, 3).Value = "Designation";
                worksheet.Cell(1, 4).Value = "Region/Department";
                worksheet.Cell(1, 5).Value = "Scale";
                worksheet.Cell(1, 6).Value = "Zone";

                // Add Data
                var list = data.ToList();
                for (int i = 0; i < list.Count; i++)
                {
                    var row = i + 2;
                    worksheet.Cell(row, 1).Value = list[i].PF_NO;
                    worksheet.Cell(row, 2).Value = list[i].NAME;
                    worksheet.Cell(row, 3).Value = list[i].JOB_DESC;
                    worksheet.Cell(row, 4).Value = list[i].DEPT_DESC;
                    worksheet.Cell(row, 5).Value = list[i].SCALE_DESC;
                    worksheet.Cell(row, 6).Value = list[i].ZONE_NAME;
                }

                worksheet.Columns().AdjustToContents(); // Auto-size columns

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream); // Save to stream
                    return stream.ToArray(); // Return as byte array
                }
            }
        }
        public async Task<(int SuccessCount, string ErrorMessage)> UploadManpowerExcelAsync(Stream fileStream)
{
    try
    {
        using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms);
        ms.Position = 0;

        using var workbook = new XLWorkbook(ms);
        var worksheet = workbook.Worksheet(1);
        var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Skip Header
        var staffList = new List<ManpowerDetail>();

        foreach (var row in rows)
        {
            staffList.Add(new ManpowerDetail
            {
                PF_NO = row.Cell(1).GetValue<string>().Trim(),
                NAME = row.Cell(2).GetValue<string>(),
                DEPT_ID = row.Cell(3).GetValue<string>(),
                DEPT_DESC = row.Cell(4).GetValue<string>(),
                SOLE_ID = row.Cell(5).GetValue<string>(),
                LOCATION = row.Cell(6).GetValue<string>(),
                LOCATION_DESC = row.Cell(7).GetValue<string>(),
                BRANCH_TYPE = row.Cell(8).GetValue<string>(),
                REGION_CODE = row.Cell(9).GetValue<string>(),
                REGION_NAME = row.Cell(10).GetValue<string>(),
                BR_CODE = row.Cell(11).GetValue<string>(),
                BR_NAME = row.Cell(12).GetValue<string>(),
                ZONE_CODE = row.Cell(13).GetValue<string>(),
                ZONE_NAME = row.Cell(14).GetValue<string>(),
                OFFICER_TYPE = row.Cell(15).GetValue<string>(),
                OFFICER_CLERK = row.Cell(16).GetValue<string>(),
                JOB_CODE = row.Cell(17).GetValue<string>(),
                JOB_DESC = row.Cell(18).GetValue<string>(),
                SCALE_CODE = row.Cell(19).GetValue<string>(),
                SCALE_DESC = row.Cell(20).GetValue<string>(),
                SPCL_OFFICER_CODE = row.Cell(21).GetValue<string>(),
                SPCL_OFFICER_DESC = row.Cell(22).GetValue<string>(),
                UBI_RECRUIT_CATG = row.Cell(23).GetValue<string>(),
                GENDER = row.Cell(24).GetValue<string>(),
                CONTACT_NO = row.Cell(25).GetValue<string>(),
                EMAIL_ID = row.Cell(26).GetValue<string>(),
                HR_STATUS = row.Cell(27).GetValue<string>(),
                TEAM_CODE = row.Cell(28).GetValue<string>(),
                TEAM_DESC=row.Cell(29).GetValue<string>()
            });
        }

        if (staffList.Any())
        {
            // Optional: Truncate table first if this is a fresh master upload
            // await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE MANPOWER_DETAILS");
            
            await _context.ManpowerDetail.AddRangeAsync(staffList);
            await _context.SaveChangesAsync();
        }
        return (staffList.Count, string.Empty);
    }
    catch (Exception ex)
    {
        return (0, ex.Message);
    }
}
        public byte[] GenerateManpowerTemplate()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("ManpowerData");

            // All 29 columns required by the database and upload service
            string[] headers = {
        "PF_NO", "NAME", "DEPT_ID", "DEPT_DESC", "SOLE_ID", "LOCATION",
        "LOCATION_DESC", "BRANCH_TYPE", "REGION_CODE", "REGION_NAME",
        "BR_CODE", "BR_NAME", "ZONE_CODE", "ZONE_NAME", "OFFICER_TYPE",
        "OFFICER_CLERK", "JOB_CODE", "JOB_DESC", "SCALE_CODE", "SCALE_DESC",
        "SPCL_OFFICER_CODE", "SPCL_OFFICER_DESC", "UBI_RECRUIT_CATG",
        "GENDER", "CONTACT_NO", "EMAIL_ID", "HR_STATUS", "TEAM_CODE", "TEAM_DESC"
    };

            // 1. Create and Format Headers
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // 2. Sample Record 1: IT Specialist (Matches your Dashboard Filters)
            worksheet.Cell(2, 1).Value = "100019"; // PF_NO
            worksheet.Cell(2, 2).Value = "ANIKET SHARMA"; // NAME
            worksheet.Cell(2, 3).Value = "DIT"; // DEPT_ID
            worksheet.Cell(2, 4).Value = "DEPT OF INFORMATION TECHNOLOGY"; // DEPT_DESC
            worksheet.Cell(2, 5).Value = "5000"; // SOLE_ID
            worksheet.Cell(2, 6).Value = "500014"; // LOCATION
            worksheet.Cell(2, 7).Value = "CO HYDERABAD"; // LOCATION_DESC
            worksheet.Cell(2, 8).Value = "ADMIN"; // BRANCH_TYPE
            worksheet.Cell(2, 9).Value = "REG01"; // REGION_CODE
            worksheet.Cell(2, 10).Value = "REGION HYDERABAD"; // REGION_NAME
            worksheet.Cell(2, 11).Value = "BR001"; // BR_CODE
            worksheet.Cell(2, 12).Value = "CO BRANCH"; // BR_NAME
            worksheet.Cell(2, 13).Value = "ZON01"; // ZONE_CODE
            worksheet.Cell(2, 14).Value = "ZONE HYDERABAD"; // ZONE_NAME
            worksheet.Cell(2, 15).Value = "OFFICER"; // OFFICER_TYPE
            worksheet.Cell(2, 16).Value = "O"; // OFFICER_CLERK
            worksheet.Cell(2, 17).Value = "J01"; // JOB_CODE
            worksheet.Cell(2, 18).Value = "MANAGER (IT)"; // JOB_DESC
            worksheet.Cell(2, 19).Value = "SC02"; // SCALE_CODE
            worksheet.Cell(2, 20).Value = "SCALE II"; // SCALE_DESC
            worksheet.Cell(2, 21).Value = "ITO"; // SPCL_OFFICER_CODE
            worksheet.Cell(2, 22).Value = "INFORMATION TECHNOLOGY OFFICER"; // SPCL_OFFICER_DESC
            worksheet.Cell(2, 23).Value = "DIRECT"; // UBI_RECRUIT_CATG
            worksheet.Cell(2, 24).Value = "MALE"; // GENDER
            worksheet.Cell(2, 25).Value = "9876543210"; // CONTACT_NO
            worksheet.Cell(2, 26).Value = "aniket@unionbank.com"; // EMAIL_ID
            worksheet.Cell(2, 27).Value = "ACTIVE"; // HR_STATUS
            worksheet.Cell(2, 28).Value = "T-GENAI"; // TEAM_CODE
            worksheet.Cell(2, 29).Value = "GENERATIVE AI RESEARCH AND IMPLEMENTATION"; // TEAM_DESC

            // 3. Sample Record 2: Generalist at Specific Branch
            worksheet.Cell(3, 1).Value = "200020";
            worksheet.Cell(3, 2).Value = "PRIYA VARMA";
            worksheet.Cell(3, 3).Value = "OPS";
            worksheet.Cell(3, 4).Value = "OPERATIONS DEPT";
            worksheet.Cell(3, 5).Value = "1234";
            worksheet.Cell(3, 6).Value = "500014";
            worksheet.Cell(3, 7).Value = "CO HYDERABAD";
            worksheet.Cell(3, 8).Value = "METRO";
            worksheet.Cell(3, 9).Value = "REG02";
            worksheet.Cell(3, 10).Value = "REGION SECUNDERABAD";
            worksheet.Cell(3, 11).Value = "BR005";
            worksheet.Cell(3, 12).Value = "MAIN BRANCH";
            worksheet.Cell(3, 13).Value = "ZON01";
            worksheet.Cell(3, 14).Value = "ZONE HYDERABAD";
            worksheet.Cell(3, 15).Value = "OFFICER";
            worksheet.Cell(3, 16).Value = "O";
            worksheet.Cell(3, 17).Value = "J05";
            worksheet.Cell(3, 18).Value = "SENIOR MANAGER";
            worksheet.Cell(3, 19).Value = "SC03";
            worksheet.Cell(3, 20).Value = "SCALE III";
            worksheet.Cell(3, 21).Value = "GEN";
            worksheet.Cell(3, 22).Value = "Not Specialist";
            worksheet.Cell(3, 23).Value = "PROMOTED";
            worksheet.Cell(3, 24).Value = "FEMALE";
            worksheet.Cell(3, 25).Value = "9123456789";
            worksheet.Cell(3, 26).Value = "priya@unionbank.com";
            worksheet.Cell(3, 27).Value = "ACTIVE";
            worksheet.Cell(3, 28).Value = "T-SB";
            worksheet.Cell(3, 29).Value = "SAVINGS BANK SUPPORT OPERATIONS";

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}