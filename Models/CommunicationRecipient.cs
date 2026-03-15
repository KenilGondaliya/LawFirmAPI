using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class CommunicationRecipient : BaseEntity
    {
        [Required]
        public long CommunicationId { get; set; }
        
        [StringLength(20)]
        public string RecipientType { get; set; } = "TO";
        
        [Required]
        [StringLength(255)]
        public string RecipientIdentifier { get; set; }
        
        [StringLength(255)]
        public string RecipientName { get; set; }
        
        public bool IsRead { get; set; } = false;
        
        public DateTime? ReadAt { get; set; }
        
        // Navigation properties
        [ForeignKey("CommunicationId")]
        public virtual Communication Communication { get; set; }
    }
}