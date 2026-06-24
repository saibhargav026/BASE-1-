using ClosedXML.Excel;
using ClosedXML.Excel;
using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class AuditService : IAuditService
    {
        private readonly AppDbContext _context;

        public AuditService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AuditSummaryDto> GetAuditSummaryByTypeAsync(string auditType)
        {
            // Note: If IS Audit uses different logic or tables, adjust the SQL accordingly.
            // This example uses the RBI logic provided previously.
            string sql = @"
                SELECT
                    COUNT(*) AS Total,
                    SUM(CASE WHEN m.status_code IN ('101','102','103','104','105','107','108','110') THEN 1 ELSE 0 END) AS OpenCount,
                    SUM(CASE WHEN m.status_code IN ('106','109') THEN 1 ELSE 0 END) AS ClosedCount
                FROM rbi_ite_data r
                JOIN vertical_mapping_rbi_ite m ON m.ref_no = r.ref_no
                WHERE r.del_flg = 'N'
                  AND m.del_flag = 'N'
                  AND m.primary_vertical = 'Y'";

            var summary = new AuditSummaryDto();

            try
            {
                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;
                    _context.Database.OpenConnection();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            summary.Total = reader.GetInt32(0);
                            summary.Open = reader.IsDBNull(1) ? 0 : Convert.ToInt32(reader.GetValue(1));
                            summary.Closed = reader.IsDBNull(2) ? 0 : Convert.ToInt32(reader.GetValue(2));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database Error: {ex.Message}");
            }
            finally
            {
                _context.Database.CloseConnection();
            }

            return summary;
        }
        public async Task<List<AuditDetailDto>> GetRbiAuditDetailsAsync()
        {
            // Explicitly use _context.AuditRbi
            return await _context.AuditRbi
                .AsNoTracking()
                .OrderByDescending(x => x.DATE_OF_ENTRY) // Now it knows x is of type AuditRbi
                .Select(x => new AuditDetailDto
                {
                    S_NO = x.S_NO,
                    VERTICAL = x.VERTICAL,
                    TEAM = x.TEAM,
                    DATE_OF_ENTRY = x.DATE_OF_ENTRY,
                    TOTAL = x.TOTAL,
                    OPEN = x.OPEN,
                    CLOSED = x.CLOSED
                })
                .ToListAsync();
        }
      

        public byte[] ExportRbiAuditToExcel(List<AuditDetailDto> data)
    {
        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("RBI Audit Details");

            // Define Headers
            worksheet.Cell(1, 1).Value = "Sno";
            worksheet.Cell(1, 2).Value = "Vertical";
            worksheet.Cell(1, 3).Value = "Team";
            worksheet.Cell(1, 4).Value = "Date of Entry";
            worksheet.Cell(1, 5).Value = "Total Observations";
            worksheet.Cell(1, 6).Value = "Open";
            worksheet.Cell(1, 7).Value = "Closed";

            // Styling the header
            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#1976D2");
            headerRow.Style.Font.FontColor = XLColor.White;

            // Populate Data Rows
            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                int row = i + 2;
                worksheet.Cell(row, 1).Value = item.S_NO;
                worksheet.Cell(row, 2).Value = item.VERTICAL;
                worksheet.Cell(row, 3).Value = item.TEAM;
                worksheet.Cell(row, 4).Value = item.DATE_OF_ENTRY?.ToString("dd-MMM-yyyy");
                worksheet.Cell(row, 5).Value = item.TOTAL;
                worksheet.Cell(row, 6).Value = item.OPEN;
                worksheet.Cell(row, 7).Value = item.CLOSED;
            }

            worksheet.Columns().AdjustToContents();

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
        }
    }
        public byte[] GenerateRbiAuditExcelExport(IEnumerable<AuditDetailDto> data)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("RBI Audit Details");

                // Define Headers
                var headers = new[] { "Sno", "Vertical", "Team", "Date of Entry", "Total Observations", "Open", "Closed" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cell(1, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1976D2"); // Match Portal Blue
                    cell.Style.Font.FontColor = XLColor.White;
                }

                // Populate Data
                int currentRow = 2;
                foreach (var item in data)
                {
                    worksheet.Cell(currentRow, 1).Value = item.S_NO;
                    worksheet.Cell(currentRow, 2).Value = item.VERTICAL;
                    worksheet.Cell(currentRow, 3).Value = item.TEAM;
                    worksheet.Cell(currentRow, 4).Value = item.DATE_OF_ENTRY?.ToString("dd-MMM-yyyy");
                    worksheet.Cell(currentRow, 5).Value = item.TOTAL;
                    worksheet.Cell(currentRow, 6).Value = item.OPEN;
                    worksheet.Cell(currentRow, 7).Value = item.CLOSED;
                    currentRow++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }

        public byte[] GenerateRbiAuditTemplate()
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Template");
                    var headers = new[] { "VERTICAL", "TEAM", "DATE_OF_ENTRY", "TOTAL", "OPEN", "CLOSED" };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = worksheet.Cell(1, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    }

                    // Add a sample row for user guidance
                    worksheet.Cell(2, 1).Value = "Network";
                    worksheet.Cell(2, 2).Value = "Switching";
                    worksheet.Cell(2, 3).Value = DateTime.Now.ToString("dd-MMM-yyyy");
                    worksheet.Cell(2, 4).Value = 10;
                    worksheet.Cell(2, 5).Value = 4;
                    worksheet.Cell(2, 6).Value = 6;

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        return stream.ToArray();
                    }
                }
            }

        public async Task<bool> UploadRbiAuditDataAsync(Stream fileStream)
        {
            try
            {
                using (var workbook = new XLWorkbook(fileStream))
                {
                    var worksheet = workbook.Worksheet(1);
                    // Get all rows that have data, skipping the header
                    var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                    foreach (var row in rows)
                    {
                        var entry = new AuditRbi
                        {
                            // Use GetString() to avoid cast errors on text
                            VERTICAL = row.Cell(1).Value.ToString(),
                            TEAM = row.Cell(2).Value.ToString(),

                            // Safe Date Conversion
                            DATE_OF_ENTRY = GetSafeDateTime(row.Cell(3)),

                            // Safe Numeric Conversion
                            TOTAL = GetSafeInt(row.Cell(4)),
                            OPEN = GetSafeInt(row.Cell(5)),
                            CLOSED = GetSafeInt(row.Cell(6)),

                            TYPE_OF_AUDIT = "RBI Audit"
                        };

                        _context.AuditRbi.Add(entry);
                    }
                    return await _context.SaveChangesAsync() > 0;
                }
            }
            catch (Exception ex)
            {
                // Log the exact row/cell causing the issue if needed
                Console.WriteLine($"Upload logic error: {ex.Message}");
                throw;
            }
        }

        // Helper method to handle Integer casts safely
        private int GetSafeInt(IXLCell cell)
        {
            if (cell.IsEmpty()) return 0;
            if (double.TryParse(cell.Value.ToString(), out double val))
                return (int)val;
            return 0;
        }

        // Helper method to handle Date casts safely
        private DateTime? GetSafeDateTime(IXLCell cell)
        {
            if (cell.IsEmpty()) return null;
            try
            {
                return cell.GetDateTime();
            }
            catch
            {
                if (DateTime.TryParse(cell.Value.ToString(), out DateTime dt))
                    return dt;
                return null;
            }
        }
        public async Task<AuditSummaryDto> GetSummaryByTypeAsync(string auditType)
        {
            // 1. Logic for IS Audit
            if (auditType == "IS Audit")
            {
                var isSummary = new AuditSummaryDto();
                var connection = _context.Database.GetDbConnection();

                try
                {
                    if (connection.State != System.Data.ConnectionState.Open)
                        await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        // 1. Fetch Total Count using Raw SQL
                        command.CommandText = "SELECT COUNT(*) FROM AUDIT_IS";
                        isSummary.Total = Convert.ToInt32(await command.ExecuteScalarAsync());

                        // 2. Fetch Risk Distribution using Raw SQL
                        // This ensures we get HIGH, MEDIUM, LOW directly from the table
                        command.CommandText = @"
                    SELECT APTH_RISK, COUNT(*) 
                    FROM AUDIT_IS 
                    WHERE APTH_RISK IS NOT NULL 
                    GROUP BY APTH_RISK";

                        isSummary.RiskDistribution = new List<ChartDataPoint>();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                isSummary.RiskDistribution.Add(new ChartDataPoint
                                {
                                    Label = reader.GetString(0).Trim().ToUpper(),
                                    Value = Convert.ToDouble(reader.GetValue(1))
                                });
                            }
                        }
                    }

                    // Default dashboard logic
                    isSummary.Open = isSummary.Total;
                    isSummary.Closed = 0;
                }
                catch (Exception ex)
                {
                    // Log the error to see if it's a permission/table not found error
                    Console.WriteLine($"Raw SQL Error: {ex.Message}");
                }
                finally
                {
                    // Do not close connection if EF Core is managing it, 
                    // but if you opened it manually, you should handle state.
                }

                return isSummary;
            }
            else
            {
                // 2. Logic for RBI Audit (Existing SQL logic)
                string sql = @"
        SELECT
            COUNT(*) AS Total,
            SUM(CASE WHEN m.status_code IN ('101','102','103','104','105','107','108','110') THEN 1 ELSE 0 END) AS Open,
            SUM(CASE WHEN m.status_code IN ('106','109') THEN 1 ELSE 0 END) AS Closed
        FROM rbi_ite_data r
        JOIN vertical_mapping_rbi_ite m ON m.ref_no = r.ref_no
        WHERE r.del_flg = 'N'
          AND m.del_flag = 'N'
          AND m.primary_vertical = 'Y'";

                try
                {
                    using (var command = _context.Database.GetDbConnection().CreateCommand())
                    {
                        command.CommandText = sql;
                        await _context.Database.OpenConnectionAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new AuditSummaryDto
                                {
                                    Total = reader.GetInt32(0),
                                    Open = reader.IsDBNull(1) ? 0 : Convert.ToInt32(reader.GetValue(1)),
                                    Closed = reader.IsDBNull(2) ? 0 : Convert.ToInt32(reader.GetValue(2))
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Dashboard DB Error: {ex.Message}");
                }
                finally
                {
                    await _context.Database.CloseConnectionAsync();
                }
            }
                return new AuditSummaryDto();
            
        }

        public async Task<List<AuditDetailDto>> GetDetailsByTypeAsync(string auditType)
        {
            if (auditType == "IS Audit")
            {
                // Fetch from DB as List first to handle string-to-date conversion in C#
                var rawData = await _context.AuditIs
                    .OrderBy(x => x.S_NO)
                    .ToListAsync();

                return rawData.Select(x => new AuditDetailDto
                {
                    S_NO = x.S_NO,
                    VERTICAL = x.VERTICAL,
                    TEAM = x.BRAN_NAME,
                    // Manual Parsing: Convert string from Entity to DateTime? for DTO
                    DATE_OF_ENTRY = DateTime.TryParse(x.BAD_AUDCMCCDT, out var dt1) ? dt1 : null,
                    REPORT_RELEASE_DATE = DateTime.TryParse(x.AUDIT_REPORT_RELEASE_DATE, out var dt2) ? dt2 : null,
                    PROD_DESC = x.PROD_DESC,
                    RISK_LEVEL = x.APTH_RISK,
                    AUDIT_COMMENT = x.APAD_COMM,
                    STATUS = x.STATUS
                }).ToList();
            }
            else
            {

                // RBI Audit Logic
                return await _context.AuditRbi
                    .OrderBy(x => x.S_NO)
                    .Select(x => new AuditDetailDto
                    {
                        S_NO = x.S_NO,
                        VERTICAL = x.VERTICAL,
                        TEAM = x.TEAM,
                        DATE_OF_ENTRY = x.DATE_OF_ENTRY,
                        REPORT_RELEASE_DATE = null, // Must explicitly set to null to match the IS Audit structure
                        TOTAL = x.TOTAL,
                        OPEN = x.OPEN,
                        CLOSED = x.CLOSED
                    }).ToListAsync();
            }
        }
        public async Task<bool> UploadIsAuditDataAsync(Stream fileStream)
        {
            using (var workbook = new XLWorkbook(fileStream))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                foreach (var row in rows)
                {
                    var entry = new AuditIs
                    {
                        BRAN_NAME = row.Cell(1).GetValue<string>(),
                        BRAN_CODE = row.Cell(2).GetValue<string>(),
                        // FIX: Get as string directly because the Entity property is string
                        BAD_AUDCMCCDT = row.Cell(3).GetValue<string>(),
                        AUDIT_REPORT_RELEASE_DATE = row.Cell(4).GetValue<string>(),

                        BRAN_PHASE = GetSafeInt(row.Cell(5)),
                        APTH_AUDPT = GetSafeInt(row.Cell(6)),
                        APPD_PROD_CODE = row.Cell(7).GetValue<string>(),
                        PROD_DESC = row.Cell(8).GetValue<string>(),
                        APAD_COMM = row.Cell(9).GetValue<string>(),
                        APAD_IP_ADDRESS = row.Cell(10).GetValue<string>(),
                        APTH_RISK = row.Cell(11).GetValue<string>(),
                        APAD_POTENCOMM = row.Cell(12).GetValue<string>(),
                        APAD_RECOMCOMM = row.Cell(13).GetValue<string>(),

                        PENDING_AT_DIT_MAKER = row.Cell(14).GetValue<string>(),
                        DIT_COMP_MKR_TIME = row.Cell(15).GetValue<string>(), // Changed to string
                        PENDING_AT_DIT_CHECKER = row.Cell(16).GetValue<string>(),
                        DIT_COMP_CHKR_TIME = row.Cell(17).GetValue<string>(), // Changed to string

                        PENDING_AT_IT_MAKER = row.Cell(18).GetValue<string>(),
                        IT_COMP_MKR_TIME = row.Cell(19).GetValue<string>(), // Changed to string
                        PENDING_AT_IT_CHECKER = row.Cell(20).GetValue<string>(),
                        IT_COMP_CHKR_TIME = row.Cell(21).GetValue<string>(), // Changed to string

                        PENDING_AT_CAID_MAKER = row.Cell(22).GetValue<string>(),
                        CAID_COMM_MKR_TIME = row.Cell(23).GetValue<string>(), // Changed to string
                        PENDING_AT_CAID_CHECKER = row.Cell(24).GetValue<string>(),
                        CAID_COMM_CHKR_TIME = row.Cell(25).GetValue<string>(), // Changed to string

                        STATUS = row.Cell(26).GetValue<string>(),
                        VERTICAL = row.Cell(27).GetValue<string>(),
                        CM = row.Cell(28).GetValue<string>(),
                        AGM = row.Cell(29).GetValue<string>()
                    };
                    _context.AuditIs.Add(entry);
                }
                return await _context.SaveChangesAsync() > 0;
            }
        }
        public byte[] GenerateIsAuditTemplate()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("IS_Audit_Template");

            // Exact column headers matching your Oracle Table structure
            string[] headers = {
        "BRAN NAME", "BRAN CODE", "BAD_AUDCMCCDT", "Audit Report Release Date",
        "BRAN PHASE", "APTH_AUDPT", "APPD_PROD_CODE", "PROD_DESC", "APAD_COMM",
        "APAD_IP_ADDRESS", "APTH_RISK", "APAD_POTENCOMM", "APAD_RECOMCOMM",
        "PENDING_AT_DIT_MAKER", "DIT_COMP_MKR_TIME", "PENDING_AT_DIT_CHECKER",
        "DIT_COMP_CHKR_TIME", "PENDING_AT_IT_MAKER", "IT_COMP_MKR_TIME",
        "PENDING_AT_IT_CHECKER", "IT_COMP_CHKR_TIME", "PENDING_AT_CAID_MAKER",
        "CAID_COMM_MKR_TIME", "PENDING_AT_CAID_CHECKER", "CAID_COMM_CHKR_TIME",
        "STATUS", "VERTICAL", "CM", "AGM"
    };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2196F3"); // MudBlazor Info Color
                cell.Style.Font.FontColor = XLColor.White;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
        public byte[] ExportDetailsToExcel(IEnumerable<AuditDetailDto> data, string auditType)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Audit_Export");

                // 1. Define Headers exactly as displayed in the UI Table
                string[] headers = auditType == "IS Audit"
                    ? new[] { "Sno", "Branch", "Risk", "Audit Subject", "Report Release Date", "Observation" }
                    : new[] { "Sno", "Vertical", "Team", "Date", "Total", "Open", "Closed" };

                // Apply Header Styling
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cell(1, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1976D2"); // Consistent with your UI
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                }

                int row = 2;
                foreach (var item in data)
                {
                    // Column 1: Sno
                    worksheet.Cell(row, 1).Value = item.S_NO;

                    if (auditType == "IS Audit")
                    {
                        // Column 2: Branch (Service maps BRAN_NAME to TEAM)
                        worksheet.Cell(row, 2).Value = item.TEAM;

                        // Column 3: Risk Level
                        worksheet.Cell(row, 3).Value = item.RISK_LEVEL;

                        // Color code the Risk text to match UI Chips
                        var riskCell = worksheet.Cell(row, 3);
                        if (item.RISK_LEVEL?.ToUpper() == "HIGH") riskCell.Style.Font.FontColor = XLColor.Red;
                        else if (item.RISK_LEVEL?.ToUpper() == "MEDIUM") riskCell.Style.Font.FontColor = XLColor.Orange;
                        else if (item.RISK_LEVEL?.ToUpper() == "LOW") riskCell.Style.Font.FontColor = XLColor.Green;

                        // Column 4: Audit Subject (Mapped from PROD_DESC)
                        worksheet.Cell(row, 4).Value = item.PROD_DESC;

                        // Column 5: Report Release Date
                        worksheet.Cell(row, 5).Value = item.REPORT_RELEASE_DATE?.ToString("dd-MMM-yyyy") ?? "N/A";

                        // Column 6: Observation (Mapped from AUDIT_COMMENT)
                        worksheet.Cell(row, 6).Value = item.AUDIT_COMMENT;
                    }
                    else
                    {
                        // RBI Audit mapping
                        worksheet.Cell(row, 2).Value = item.VERTICAL;
                        worksheet.Cell(row, 3).Value = item.TEAM;
                        worksheet.Cell(row, 4).Value = item.DATE_OF_ENTRY?.ToString("dd-MMM-yyyy") ?? "N/A";
                        worksheet.Cell(row, 5).Value = item.TOTAL;
                        worksheet.Cell(row, 6).Value = item.OPEN;
                        worksheet.Cell(row, 7).Value = item.CLOSED;
                    }
                    row++;
                }

                // 3. Formatting for Readability
                worksheet.Columns().AdjustToContents();

                if (auditType == "IS Audit")
                {
                    // Observation column can be very long (CLOB), so we wrap it
                    var obsCol = worksheet.Column(6);
                    obsCol.Style.Alignment.WrapText = true;
                    obsCol.Width = 60; // Fixed width for easier reading

                    // Branch and Subject columns
                    worksheet.Column(2).Width = 30;
                    worksheet.Column(4).Width = 40;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
        public async Task<AuditSummaryDto> GetIsAuditDashboardDataAsync()
        {
            var summary = new AuditSummaryDto();

            // 1. Basic Counts
            summary.Total = await _context.AuditIs.CountAsync();
            summary.Closed = await _context.AuditIs.CountAsync(x => x.STATUS == "Complied");
            summary.Open = summary.Total - summary.Closed;

            // 2. Risk Distribution (Critical, High, Medium, Low)
            summary.RiskDistribution = await _context.AuditIs
                .Where(x => !string.IsNullOrEmpty(x.APTH_RISK))
                .GroupBy(x => x.APTH_RISK)
                .Select(g => new ChartDataPoint
                {
                    Label = g.Key!,
                    Value = (double)g.Count()
                }).ToListAsync();

            // 3. Observations per Application (Top 10)
            summary.ObservationsByApp = await _context.AuditIs
                .GroupBy(x => x.PROD_DESC) // Or BRAN_NAME depending on your preference
                .Select(g => new ChartDataPoint
                {
                    Label = g.Key ?? "Unknown",
                    Value = (double)g.Count()
                })
                .OrderByDescending(x => x.Value)
                .Take(10)
                .ToListAsync();

            return summary;
        }
    }
}