using ClosedXML.Excel;
using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class SocialMediaService : ISocialMediaService
    {
        private readonly AppDbContext _context;

        public SocialMediaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SocialMedia>> GetAllPostsAsync()
        {
            var records = await _context.SocialMedia.AsNoTracking().ToListAsync();

            foreach (var record in records)
            {
                // Standardize Status for UI
                record.STATUS = record.STATUS?.Trim().Equals("Resolved", StringComparison.OrdinalIgnoreCase) == true
                                ? "Resolved" : "Pending";
            }
            return records;
        }

        public SocialMediaDashboardStats GetDashboardStats(List<SocialMedia> data)
        {
            var stats = new SocialMediaDashboardStats();
            if (data == null || !data.Any()) return stats;

            int total = data.Count;
            int resolved = data.Count(x => x.STATUS == "Resolved");
            int pending = total - resolved;

            stats.TotalPosts = total;
            stats.ResolvedCount = resolved;
            stats.PendingCount = pending;
            stats.InProgressCount = pending;

            stats.StatusData = new double[] { (double)resolved, (double)pending };
            stats.StatusLabels = new[] { "Resolved Issues", "Pending Issues" };

            var deptGroups = data.GroupBy(x => x.DEPARTMENT ?? "Unknown")
                                 .Select(g => new { Name = g.Key, Count = (double)g.Count() })
                                 .OrderByDescending(x => x.Count)
                                 .Take(5).ToList();

            stats.DeptLabels = deptGroups.Select(x => x.Name).ToArray();
            stats.DeptData = deptGroups.Select(x => x.Count).ToArray();

            return stats;
        }

        public byte[] GenerateSocialMediaSampleExcel()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Sample Template");
            var headers = new[] { "POSTED_BY", "DATE_POSTED", "SHARED_WITH_TEAM_ON", "DEPARTMENT", "CM", "AGM", "DGM", "STATUS", "SCREENSHOT", "TEAM_RESPONSE", "TEAM_COMMENT_FB", "ISSUE_REPORTED" };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#B3C1FF"); // Light Blue
            }

            // Real data from tracker for samples
            var sampleData = new List<object[]> {
                new object[] { "Pradeep Pednekar", "2025-11-02", "2025-12-02", "CTS", "SINGH,DEVENDRA", "VIJAYA LAKSHMI", "C.G NARAYANAN", "Resolved", "", "Issues resolved.", "", "Retransmit issues in webbic..." },
                new object[] { "Sweta Verma", "2025-11-02", "2025-12-02", "Advances", "NARESH KUMAR", "NANNESHA", "SANTOSH KUMAR", "Resolved", "", "Confirmed resolution.", "", "Process charge debited incorrectly..." }
            };

            for (int r = 0; r < sampleData.Count; r++)
                for (int c = 0; c < sampleData[r].Length; c++)
                    worksheet.Cell(r + 2, c + 1).Value = sampleData[r][c]?.ToString();

            worksheet.Columns().AdjustToContents();
            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }

        public async Task<(int SuccessCount, string ErrorMessage)> UploadSocialMediaExcelAsync(Stream fileStream)
        {
            try
            {
                using var ms = new MemoryStream();
                await fileStream.CopyToAsync(ms);
                using var workbook = new XLWorkbook(ms);
                var rows = workbook.Worksheet(1).RangeUsed().RowsUsed().Skip(1);
                var list = new List<SocialMedia>();

                foreach (var row in rows)
                {
                    string GetVal(int c) => row.Cell(c).Value.ToString().Trim();
                    DateTime? ParseDate(int c)
                    {
                        var cell = row.Cell(c);
                        if (cell.IsEmpty()) return null;
                        if (cell.DataType == XLDataType.DateTime) return cell.GetDateTime();
                        return DateTime.TryParse(cell.Value.ToString(), out var dt) ? dt : null;
                    }

                    list.Add(new SocialMedia
                    {
                        POSTED_BY = GetVal(1),
                        DATE_POSTED = ParseDate(2),
                        SHARED_WITH_TEAM_ON = ParseDate(3),
                        DEPARTMENT = GetVal(4),
                        CM = GetVal(5),
                        AGM = GetVal(6),
                        DGM = GetVal(7),
                        STATUS = GetVal(8),
                        SCREENSHOT = GetVal(9),
                        TEAM_RESPONSE = GetVal(10),
                        TEAM_COMMENT_FB = GetVal(11),
                        ISSUE_REPORTED = GetVal(12)
                    });
                }
                _context.SocialMedia.AddRange(list);
                int count = await _context.SaveChangesAsync();
                return (count, "");
            }
            catch (Exception ex) { return (0, ex.Message); }
        }
        public async Task<List<string>> GetDistinctDepartmentsAsync()
        {
            return await _context.SocialMedia
                .AsNoTracking()
                .Where(x => !string.IsNullOrEmpty(x.DEPARTMENT))
                .Select(x => x.DEPARTMENT)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();
        }
    }

}