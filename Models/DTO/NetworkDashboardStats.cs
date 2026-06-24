namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class NetworkDashboardStats
    {
        // IP Phones Chart
        public double[] ZonePieData { get; set; } = Array.Empty<double>();
        public string[] ZonePieLabels { get; set; } = Array.Empty<string>();

        // Primary Providers Chart
        public double[] PrimaryPieData { get; set; } = Array.Empty<double>();
        public string[] PrimaryPieLabels { get; set; } = Array.Empty<string>();

        // Secondary Providers Chart
        public double[] SecondaryPieData { get; set; } = Array.Empty<double>();
        public string[] SecondaryPieLabels { get; set; } = Array.Empty<string>();

        // Filter Options
        public List<string> DistinctZones { get; set; } = new();
        public List<string> DistinctRegions { get; set; } = new();
    }
}
