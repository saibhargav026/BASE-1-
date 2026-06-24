namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class HyperAutoDashboardStats
    {
        public int TotalProcesses { get; set; }
        public decimal TotalManhoursSaved { get; set; }
        public int TopPerformingDeptCount { get; set; }

        // For Charts
        public double[] DeptWiseData { get; set; } = Array.Empty<double>();
        public string[] DeptLabels { get; set; } = Array.Empty<string>();
    }
}