using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;

namespace DIT_DIARY_PORTAL.Interfaces
{
    public interface IBudgetService
    {
        Task<List<BudgetUtilization>> GetBudgetUtilizationsAsync();
        Task AddBudgetAsync(BudgetUtilization item);
        Task UpdateBudgetAsync(BudgetUtilization item);
        Task<int> UploadBudgetExcelAsync(Stream browserStream);

        // Logical calculations moved from Razor
        BudgetDashboardStats GetDashboardStats(List<BudgetUtilization> allData, string view, string fy, string month, string quarter);
        decimal CalculateQuarterlyTotal(List<BudgetUtilization> allData, string category, string quarter, string view, string fy);
        IEnumerable<BudgetUtilization> GetFilteredList(List<BudgetUtilization> allData, string budgetType, string fy, string month, string quarter, BudgetUtilization addingItem);
        public byte[] GenerateSampleExcel();
        byte[] ExportToExcel(List<BudgetUtilization> data); 
    }
}
