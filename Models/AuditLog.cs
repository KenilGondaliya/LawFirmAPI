using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class AuditLog : BaseEntity
    {
        public long? UserId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Action { get; set; }
        
        [StringLength(50)]
        public string EntityType { get; set; }
        
        public long? EntityId { get; set; }
        
        public string OldValues { get; set; } // JSON
        public string NewValues { get; set; } // JSON
        
        [StringLength(45)]
        public string IpAddress { get; set; }
        
        public string UserAgent { get; set; }
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}