using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("DocumentVersions")]
    public class DocumentVersion
    {
        [Key]
        public long Id { get; set; }
        
        public long DocumentId { get; set; }
        
        public int Version { get; set; }
        
        [Required]
        [StringLength(500)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        public string FilePath { get; set; } = string.Empty;
        
        public long? FileSize { get; set; }
        
        public string? ChangeSummary { get; set; }
        
        public long UploadedBy { get; set; }
        
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; } = null!;
        
        [ForeignKey("UploadedBy")]
        public virtual User UploadedByUser { get; set; } = null!;
    }
}