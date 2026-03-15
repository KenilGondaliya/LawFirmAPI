using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class ContactAddress : BaseEntity
    {
        [Required]
        public long ContactId { get; set; }
        
        [StringLength(20)]
        public string AddressType { get; set; } = "HOME";
        
        [Required]
        public string AddressLine1 { get; set; }
        
        public string AddressLine2 { get; set; }
        
        [StringLength(100)]
        public string City { get; set; }
        
        [StringLength(100)]
        public string State { get; set; }
        
        [StringLength(20)]
        public string PostalCode { get; set; }
        
        [StringLength(100)]
        public string Country { get; set; }
        
        public bool IsPrimary { get; set; } = false;
        
        // Navigation properties
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; }
    }
}