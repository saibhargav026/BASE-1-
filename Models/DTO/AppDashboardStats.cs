namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class AppDashboardStats
    {
        // Criticality Chart
        public double[] CriticalityData { get; set; } = Array.Empty<double>();
        public string[] CriticalityLabels { get; set; } = Array.Empty<string>();

        // Hosting Distribution Chart
        public double[] HostingData { get; set; } = Array.Empty<double>();
        public string[] HostingLabels { get; set; } = Array.Empty<string>();

        // Dropdown Lists
        public List<string> DistinctCriticalities { get; set; } = new();
        public List<string> DistinctHostingTypes { get; set; } = new();
    }
}
