using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class RolePermission
    {
        public long RoleId { get; set; }
        public long PermissionId { get; set; }
        public long? GrantedBy { get; set; }
        public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }
        
        [ForeignKey("PermissionId")]
        public virtual Permission Permission { get; set; }
        
        [ForeignKey("GrantedBy")]
        public virtual User GrantedByUser { get; set; }
    }
}