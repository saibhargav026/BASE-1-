namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class PmsDashboardStats
    {
        public int TotalTicketsReceived { get; set; }
        public int TotalReleasedToProd { get; set; }
        public double[] StatusChartData { get; set; } = Array.Empty<double>();
        public string[] StatusChartLabels { get; set; } = Array.Empty<string>();
    }
}