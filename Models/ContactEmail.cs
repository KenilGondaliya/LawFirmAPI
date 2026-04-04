using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class ContactEmail : BaseEntity
    {
        [Required]
        public long ContactId { get; set; }
        
        [StringLength(20)]
        public string EmailType { get; set; } = "PERSONAL";
        
        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }
        
        public bool IsPrimary { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; }
    }
}