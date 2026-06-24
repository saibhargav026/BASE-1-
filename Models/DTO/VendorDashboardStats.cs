namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class VendorDashboardStats
    {
        // ... existing dropdown properties ...

        public double TotalFmsCost { get; set; }
        public double TotalAmcCost { get; set; }
        public double TotalAtcCost { get; set; }

        // FMS Chart Data
        public double[] FmsPieData { get; set; } = Array.Empty<double>();
        public string[] FmsPieLabels { get; set; } = Array.Empty<string>();

        // AMC Chart Data
        public double[] AmcPieData { get; set; } = Array.Empty<double>();
        public string[] AmcPieLabels { get; set; } = Array.Empty<string>();

        // ATS Chart Data
        public double[] AtsPieData { get; set; } = Array.Empty<double>();
        public string[] AtsPieLabels { get; set; } = Array.Empty<string>();
    }
}
