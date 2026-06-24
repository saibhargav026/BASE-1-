namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class ManpowerDashboardStats
    {
        public int TotalStaff { get; set; }
        public int ITOfficerCount { get; set; }
        public int GeneralistCount { get; set; }

        // Pie Chart Data
        public double[] SpecialistDistData { get; set; } = Array.Empty<double>();
        public string[] SpecialistDistLabels { get; set; } = Array.Empty<string>();

        // Scale Labels (X-Axis)
        public string[] ScaleLabels { get; set; } = new[] { "Scale 1", "Scale 2", "Scale 3", "Scale 4", "Scale 5", "Scale 6", "Scale 7", "Scale 8" };

        // Bar Chart Data: Separate series for IT and Generalist
        public double[] ScaleITData { get; set; } = new double[8];
        public double[] ScaleGeneralistData { get; set; } = new double[8];
    }
}