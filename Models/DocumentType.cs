using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("DocumentTypes")]
    public class DocumentType : BaseEntity
    {
        public long FirmId { get; set; }
        
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? Category { get; set; }
        
        public string? Description { get; set; }
        
        [StringLength(50)]
        public string? Icon { get; set; }
        
        public bool IsTemplate { get; set; } = false;
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
        
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}