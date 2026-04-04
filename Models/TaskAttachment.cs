using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("TaskAttachments")]
    public class TaskAttachment
    {
        [Key]
        public long Id { get; set; }
        
        public long TaskId { get; set; }
        
        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        public string FilePath { get; set; } = string.Empty;
        
        public long? FileSize { get; set; }
        
        [StringLength(100)]
        public string? MimeType { get; set; }
        
        public long UploadedBy { get; set; }
        
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("TaskId")]
        public virtual Task Task { get; set; } = null!;
        
        [ForeignKey("UploadedBy")]
        public virtual User UploadedByUser { get; set; } = null!;
    }
}