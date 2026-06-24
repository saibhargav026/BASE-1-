namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class SmsDashboardStats
    {
        public double[] ExpenditureChartData { get; set; } = Array.Empty<double>();
        public string[] ExpenditureChartLabels { get; set; } = Array.Empty<string>();

        // Add these missing properties
        public double[] VolumeChartData { get; set; } = Array.Empty<double>();
        public string[] VolumeChartLabels { get; set; } = Array.Empty<string>();

        public double[] IncomeChartData { get; set; } = Array.Empty<double>();
        public string[] IncomeChartLabels { get; set; } = Array.Empty<string>();

        public double[] ProfitLossChartData { get; set; } = Array.Empty<double>();
        public string[] ProfitLossChartLabels { get; set; } = Array.Empty<string>();

        public long TotalVolume { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalProfit { get; set; }
        public decimal TotalLoss { get; set; }

        public List<string> DistinctYears { get; set; } = new();
        public List<string> DistinctMonths { get; set; } = new();
    }
}