using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("VERTICAL_MAPPING_RBI_ITE")]
public class VerticalMappingRbiIte
{
    [Key]
    public int ID { get; set; }
    public string? REF_NO { get; set; }
    public string? STATUS_CODE { get; set; }
    public string? DEL_FLAG { get; set; } = "N";
    public string? PRIMARY_VERTICAL { get; set; } = "Y";
    public string? TEAM_CODE { get; set; }
    public string? VERTICAL_CODE { get; set; }
}