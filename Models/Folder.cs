using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Folder : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        public long? ParentFolderId { get; set; }
        
        [Required]
        [StringLength(255)]
        public string Name { get; set; }
        
        public string Description { get; set; }
        
        public string Path { get; set; }
        
        [Required]
        public long CreatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }
        
        [ForeignKey("ParentFolderId")]
        public virtual Folder ParentFolder { get; set; }
        
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; }
        
        public virtual ICollection<Document> Documents { get; set; }
        public virtual ICollection<Folder> SubFolders { get; set; }
    }
}