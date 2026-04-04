using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class ContactTag
    {
        public long ContactId { get; set; }
        public long TagId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; } = null!;
        
        [ForeignKey("TagId")]
        public virtual Tag Tag { get; set; } = null!;
    }
}