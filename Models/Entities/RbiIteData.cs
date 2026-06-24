using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("RBI_ITE_DATA")]
public class RbiIteData
{
    [Key]
    [Column("ID")]
    public int ID { get; set; }

    [Column("REF_NO")]
    public string? REF_NO { get; set; }

    [Column("DEL_FLG")]
    public string? DEL_FLG { get; set; }

    // Add this property to fix the error
    [Column("ENTRY_DATE")]
    public DateTime? ENTRY_DATE { get; set; }
}