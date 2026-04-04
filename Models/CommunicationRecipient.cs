using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("CommunicationRecipients")]
    public class CommunicationRecipient
    {
        [Key]
        public long Id { get; set; }
        
        public long CommunicationId { get; set; }
        
        [Required]
        [StringLength(10)]
        public string RecipientType { get; set; } = "TO";
        
        [Required]
        [StringLength(255)]
        public string RecipientIdentifier { get; set; } = string.Empty;
        
        [StringLength(255)]
        public string? RecipientName { get; set; }
        
        public bool IsRead { get; set; } = false;
        
        public DateTime? ReadAt { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("CommunicationId")]
        public virtual Communication Communication { get; set; } = null!;
    }
}