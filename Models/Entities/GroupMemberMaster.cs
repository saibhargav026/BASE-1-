using System.ComponentModel.DataAnnotations.Schema;

[Table("GROUP_MEMBER_MASTER", Schema = "DIT_DIARY")]
public class GroupMemberMaster
{
    [Column("GROUP_CODE")]
    public string GroupCode { get; set; } = string.Empty;

    [Column("PF_NUMBER")]
    public string PfNumber { get; set; } = string.Empty;

    [Column("MEMBER_NAME")]
    public string? MemberName { get; set; }

    [Column("STATUS")]
    public string Status { get; set; } = "ACTIVE";

    public string CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
}