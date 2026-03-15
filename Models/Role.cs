using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.Models
{
    public class Role : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        public string Description { get; set; }
        
        public bool IsSystemRole { get; set; } = false;
        
        // Navigation properties
        public virtual ICollection<UserRole> UserRoles { get; set; }
        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }
}