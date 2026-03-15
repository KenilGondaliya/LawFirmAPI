using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Document : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        public long? FolderId { get; set; }
        
        public long? DocumentTypeId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Title { get; set; }
        
        public string Description { get; set; }
        
        [Required]
        [StringLength(500)]
        public string FileName { get; set; }
        
        [Required]
        public string FilePath { get; set; }
        
        public long FileSize { get; set; }
        
        [StringLength(100)]
        public string MimeType { get; set; }
        
        [StringLength(20)]
        public string Extension { get; set; }
        
        public int Version { get; set; } = 1;
        
        public bool IsTemplate { get; set; } = false;
        
        public bool IsArchived { get; set; } = false;
        
        public long? MatterId { get; set; }
        
        public long? ContactId { get; set; }
        
        [Required]
        public long UploadedBy { get; set; }
        
        public DateTime? LastAccessedAt { get; set; }
        
        public string Metadata { get; set; } // JSON
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }
        
        [ForeignKey("FolderId")]
        public virtual Folder Folder { get; set; }
        
        [ForeignKey("DocumentTypeId")]
        public virtual DocumentType DocumentType { get; set; }
        
        [ForeignKey("MatterId")]
        public virtual Matter Matter { get; set; }
        
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; }
        
        [ForeignKey("UploadedBy")]
        public virtual User UploadedByUser { get; set; }
        
        public virtual ICollection<DocumentVersion> Versions { get; set; }
    }
}