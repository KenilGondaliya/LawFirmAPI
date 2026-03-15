using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.Models
{
    public class Permission : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Resource { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Action { get; set; }
        
        public string Description { get; set; }
        
        // Navigation properties
        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }
}