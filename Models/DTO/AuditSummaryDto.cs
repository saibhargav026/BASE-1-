namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class AuditSummaryDto
    {
        public int Total { get; set; }
        public int Open { get; set; }
        public int Closed { get; set; }
        public double[] ChartData => new double[] { (double)Open, (double)Closed };
        public string[] ChartLabels => new[] { $"Open ({Open})", $"Closed ({Closed})" };
        public List<ChartDataPoint> RiskDistribution { get; set; } = new();
        public List<ChartDataPoint> ObservationsByApp { get; set; } = new();
        public List<BranchRiskDataDto> TopBranchesRisk { get; set; } = new();
        public List<BranchRiskDataDto> BranchRiskDistribution { get; set; } = new();
    }
    public class ChartDataPoint
    {
        public string Label { get; set; }
        public double Value { get; set; }
    }
    public class BranchRiskDataDto
    {
        public string BranchName { get; set; }
        public double High { get; set; }
        public double Medium { get; set; }
        public double Low { get; set; }
    }
}