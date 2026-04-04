using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("Folders")]
    public class Folder : BaseEntity
    {
        public long FirmId { get; set; }
        
        public long? ParentFolderId { get; set; }
        
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public string? Path { get; set; }
        
        public long CreatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
        
        [ForeignKey("ParentFolderId")]
        public virtual Folder? ParentFolder { get; set; }
        
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; } = null!;
        
        public virtual ICollection<Folder> SubFolders { get; set; } = new List<Folder>();
        
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}