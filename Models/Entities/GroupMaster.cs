using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("GROUP_MASTER", Schema = "DIT_DIARY")]
public class GroupMaster
{
    [Key]
    [Column("GROUP_CODE")]
    public string GroupCode { get; set; } = string.Empty;

    [Column("APP_CODE")]
    public string? AppCode { get; set; }

    [Column("GROUP_NAME")]
    public string? GroupName { get; set; }

    [Column("IS_ACTIVE")]
    public int IsActive { get; set; } = 1;

    public string CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
}