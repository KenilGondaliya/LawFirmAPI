using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class MatterStage : BaseEntity
    {
        [Required]
        public long MatterTypeId { get; set; }
        
        [Required]
        [StringLength(255)]
        public string Name { get; set; }
        
        public string Description { get; set; }
        
        public int StageOrder { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        [ForeignKey("MatterTypeId")]
        public virtual MatterType MatterType { get; set; } = null!;
        
        public virtual ICollection<Matter> Matters { get; set; } = new List<Matter>();
    }
}