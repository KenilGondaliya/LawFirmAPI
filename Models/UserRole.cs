using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class UserRole
    {
        public long UserId { get; set; }
        public long RoleId { get; set; }
        public long? AssignedBy { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        
        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }
        
        [ForeignKey("AssignedBy")]
        public virtual User AssignedByUser { get; set; }
    }
}