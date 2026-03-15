using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Contact : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        public long? ContactTypeId { get; set; }
        
        [StringLength(20)]
        public string Prefix { get; set; }
        
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }
        
        [StringLength(100)]
        public string MiddleName { get; set; }
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; }
        
        [StringLength(20)]
        public string Suffix { get; set; }
        
        [StringLength(100)]
        public string Nickname { get; set; }
        
        [StringLength(255)]
        public string CompanyName { get; set; }
        
        [StringLength(100)]
        public string Title { get; set; }
        
        [StringLength(100)]
        public string Department { get; set; }
        
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }
        
        [StringLength(50)]
        public string Phone { get; set; }
        
        public DateTime? DateOfBirth { get; set; }
        
        public string Gender { get; set; }
        
        public string MaritalStatus { get; set; }
        
        public DateTime? Anniversary { get; set; }
        
        [StringLength(100)]
        public string Nationality { get; set; }
        
        public bool IsClient { get; set; } = false;
        
        public bool IsOpponent { get; set; } = false;
        
        public bool IsImportant { get; set; } = false;
        
        public string Notes { get; set; }
        
        public string ProfileImageUrl { get; set; }
        
        public long? CreatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }
        
        [ForeignKey("ContactTypeId")]
        public virtual ContactType ContactType { get; set; }
        
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; }
        
        public virtual ICollection<ContactAddress> Addresses { get; set; }
        public virtual ICollection<ContactPhone> Phones { get; set; }
        public virtual ICollection<ContactEmail> Emails { get; set; }
        public virtual ICollection<ContactTag> ContactTags { get; set; }
    }
}