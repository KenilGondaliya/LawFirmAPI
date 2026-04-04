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
        public string? Prefix { get; set; } // Made nullable
        
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }
        
        [StringLength(100)]
        public string? MiddleName { get; set; } // Made nullable
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; }
        
        [StringLength(20)]
        public string? Suffix { get; set; } // Made nullable
        
        [StringLength(100)]
        public string? Nickname { get; set; } // Made nullable
        
        [StringLength(255)]
        public string? CompanyName { get; set; } // Made nullable
        
        [StringLength(100)]
        public string? Title { get; set; } // Made nullable
        
        [StringLength(100)]
        public string? Department { get; set; } // Made nullable
        
        [EmailAddress]
        [StringLength(255)]
        public string? Email { get; set; } // Made nullable
        
        [StringLength(50)]
        public string? Phone { get; set; } // Made nullable
        
        public DateTime? DateOfBirth { get; set; }
        
        public string? Gender { get; set; } // Made nullable
        
        public string? MaritalStatus { get; set; } // Made nullable
        
        public DateTime? Anniversary { get; set; }
        
        [StringLength(100)]
        public string? Nationality { get; set; } // Made nullable
        
        public bool IsClient { get; set; } = false;
        
        public bool IsOpponent { get; set; } = false;
        
        public bool IsImportant { get; set; } = false;

        public bool IsAdvocate { get; set; } = false;

        public bool IsJudge { get; set; } = false;
        
        public string? Notes { get; set; } // Made nullable
        
        public string? ProfileImageUrl { get; set; } // Made nullable
        
        public long? CreatedBy { get; set; }

        public long? UpdatedBy { get; set; }

        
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

        public virtual ICollection<ContactRelationship> Relationships { get; set; } = new List<ContactRelationship>();
        
        public virtual ICollection<ContactRelationship> RelatedFrom { get; set; } = new List<ContactRelationship>();
        
        public virtual ICollection<MatterParty> MatterParties { get; set; } = new List<MatterParty>();
        
        public virtual ICollection<Models.Task> Tasks { get; set; } = new List<Models.Task>();
        
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        
        public virtual ICollection<Bill> Bills { get; set; } = new List<Bill>();
        
        public virtual ICollection<CommunicationThread> CommunicationThreads { get; set; } = new List<CommunicationThread>();
    
    }
}