using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class DocumentVersion : BaseEntity
    {
        [Required]
        public long DocumentId { get; set; }
        
        public int Version { get; set; }
        
        [Required]
        [StringLength(500)]
        public string FileName { get; set; }
        
        [Required]
        public string FilePath { get; set; }
        
        public long? FileSize { get; set; }
        
        public string ChangeSummary { get; set; }
        
        [Required]
        public long UploadedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }
        
        [ForeignKey("UploadedBy")]
        public virtual User UploadedByUser { get; set; }
    }
}