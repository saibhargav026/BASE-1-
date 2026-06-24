using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("DOCUMENT", Schema = "DIT_DIARY")]
    public class Document
    {
        [Key]
        [Column("DOC_ID")]
        public decimal DocId { get; set; }

        [Column("DOC_CODE")]
        public string? DocCode { get; set; }

        [Column("PROJECT_CODE")]
        public string? ProjectCode { get; set; }

        [Column("DOC_TYPE")]
        public string? DocType { get; set; }

        [Column("DOC_NAME")]
        public string? DocName { get; set; }

        [Column("REMARK")]
        public string? Remark { get; set; }

        [Column("FIELD1")]
        public string? Field1 { get; set; }
        [Column("FILE_CONTENT")] // Make sure this matches your DB column name
        public byte[]? FileContent { get; set; }

        [Column("FILE_NAME")] // Optional: Store the original filename
        public string? FileName { get; set; }

        [NotMapped]
        public string? ContentType { get; set; }


    }
}