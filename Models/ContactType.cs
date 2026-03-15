using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.Models
{
    public class ContactType : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        public string Description { get; set; }
        
        [StringLength(7)]
        public string Color { get; set; }
        
        public bool IsSystem { get; set; } = false;
        
        // Navigation properties
        public virtual ICollection<Contact> Contacts { get; set; }
    }
}