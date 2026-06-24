public class SocialMediaDashboardStats
{
    public int TotalPosts { get; set; }
    public int ResolvedCount { get; set; }
    public int OpenCount { get; set; }
    public int InProgressCount { get; set; }

    // Status Charts
    public double[] StatusData { get; set; } = Array.Empty<double>();
    public string[] StatusLabels { get; set; } = Array.Empty<string>();

    // Dept Charts
    public double[] DeptData { get; set; } = Array.Empty<double>();
    public string[] DeptLabels { get; set; } = Array.Empty<string>();

    // Managerial Workload
    public double[] ManagerData { get; set; } = Array.Empty<double>();
    public string[] ManagerLabels { get; set; } = Array.Empty<string>();
    public string[] StatusPieLabels { get; set; } = Array.Empty<string>();
    public double[] StatusPieData { get; set; } = Array.Empty<double>();
    public int TotalComplaints { get; set; }
    public int PendingCount { get; set; }
}