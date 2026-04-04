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
        public virtual ICollection<UserFirm> UserFirms { get; set; } = new List<UserFirm>();
        
        public virtual FirmSettings? FirmSettings { get; set; }
        
        public virtual ICollection<Contact> Contacts { get; set; } = new List<Contact>();
        
        public virtual ICollection<Matter> Matters { get; set; } = new List<Matter>();
        
        public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
        
        public virtual ICollection<Models.Task> Tasks { get; set; } = new List<Models.Task>();
        
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        
        public virtual ICollection<CalendarEvent> CalendarEvents { get; set; } = new List<CalendarEvent>();
        
        public virtual ICollection<Bill> Bills { get; set; } = new List<Bill>();
        
        public virtual ICollection<CommunicationThread> CommunicationThreads { get; set; } = new List<CommunicationThread>();
        
        public virtual ICollection<RecentActivity> RecentActivities { get; set; } = new List<RecentActivity>();
    
    }
}