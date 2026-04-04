using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class ContactPhone : BaseEntity
    {
        [Required]
        public long ContactId { get; set; }
        
        [StringLength(20)]
        public string PhoneType { get; set; } = "MOBILE";
        
        [Required]
        [StringLength(50)]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [StringLength(5)]
        public string CountryCode { get; set; }
        
        [StringLength(10)]
        public string Extension { get; set; }
        
        public bool IsPrimary { get; set; } = false;
        
        public bool IsWhatsApp { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; } = null!;
    }
}