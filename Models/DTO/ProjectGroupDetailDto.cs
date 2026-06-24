namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class ProjectGroupDetailDto
    {
        public string AppCode { get; set; }
        public string GroupCode { get; set; }
        public string GroupType { get; set; }
        public string GroupName { get; set; }
        public string Section { get; set; }
        public string GroupOwnerCode { get; set; }
        public string PfNumber { get; set; }
        public string MemberName { get; set; }
        public string Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public object ProjectName { get; internal set; }
        public object ProjectCode { get; internal set; }
    }
}