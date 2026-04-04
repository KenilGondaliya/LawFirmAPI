using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("BillStatuses")]
    public class BillStatus : BaseEntity
    {
        public long FirmId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(7)]
        public string? Color { get; set; }
        
        public bool IsDefault { get; set; } = false;
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
        
        public virtual ICollection<Bill> Bills { get; set; } = new List<Bill>();
    }
}