using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Tag : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [StringLength(7)]
        public string Color { get; set; } = "#808080";
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
        
        public virtual ICollection<ContactTag> ContactTags { get; set; } = new List<ContactTag>();

    }
}