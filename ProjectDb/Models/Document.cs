using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectDb.Models
{
    public class Document
    {
        public int Id { get; set; }

        public int? ProjectId { get; set; }

        [Required]
        [StringLength(500)]
        public string FileName { get; set; }

        [Required]
        [StringLength(1000)]
        public string FilePath { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        // Navigation property
        [ForeignKey("ProjectId")]
        public Project Project { get; set; }
    }
}
