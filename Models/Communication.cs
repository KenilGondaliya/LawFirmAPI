using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("Communications")]
    public class Communication : BaseEntity
    {
        public long ThreadId { get; set; }
        
        [StringLength(255)]
        public string? MessageId { get; set; }
        
        [StringLength(255)]
        public string? InReplyTo { get; set; }
        
        [Required]
        [StringLength(20)]
        public string SenderType { get; set; } = string.Empty;
        
        public long? SenderId { get; set; }
        
        [StringLength(255)]
        public string? SenderEmail { get; set; }
        
        [StringLength(255)]
        public string? SenderName { get; set; }
        
        [Required]
        [StringLength(20)]
        public string RecipientType { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Subject { get; set; }
        
        public string? Body { get; set; }
        
        public string? BodyPreview { get; set; }
        
        public bool HasAttachments { get; set; } = false;
        
        public bool IsRead { get; set; } = false;
        
        public bool IsStarred { get; set; } = false;
        
        public bool IsDraft { get; set; } = false;
        
        public bool IsTrash { get; set; } = false;
        
        public DateTime? SentAt { get; set; }
        
        public DateTime? ReceivedAt { get; set; }
        
        // Navigation properties
        [ForeignKey("ThreadId")]
        public virtual CommunicationThread Thread { get; set; } = null!;
        
        [ForeignKey("SenderId")]
        public virtual User? Sender { get; set; }
        
        public virtual ICollection<CommunicationRecipient> Recipients { get; set; } = new List<CommunicationRecipient>();
        
        public virtual ICollection<CommunicationAttachment> Attachments { get; set; } = new List<CommunicationAttachment>();
    }
}