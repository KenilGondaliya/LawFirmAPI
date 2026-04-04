using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class MatterType : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [Required]
        [StringLength(20)]
        public string Category { get; set; } // LITIGATION, NON_LITIGATION
        
        public string Description { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }
        
        public virtual ICollection<Matter> Matters { get; set; } = new List<Matter>();
        public virtual ICollection<MatterStage> MatterStages { get; set; } = new List<MatterStage>();
    }
}