using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.Models
{
    public class Firm : BaseEntity
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; }
        
        [StringLength(255)]
        public string? LegalName { get; set; }
        
        [StringLength(100)]
        public string RegistrationNumber { get; set; }
        
        [StringLength(100)]
        public string TaxNumber { get; set; }
        
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }
        
        [StringLength(50)]
        public string Phone { get; set; }
        
        [StringLength(255)]
        public string Website { get; set; }
        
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
        
        public string? LogoUrl { get; set; }
        
        // Navigation properties
        public virtual ICollection<UserFirm> UserFirms { get; set; }
        public virtual FirmSettings FirmSettings { get; set; }
    }
}