using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class TaskPriority : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        
        [StringLength(7)]
        public string Color { get; set; }
        
        public int Level { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
        
        public virtual ICollection<Task> Tasks { get; set; } = new List<Models.Task>();
    }
}