using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Notification : BaseEntity
    {
        [Required]
        public long UserId { get; set; }
        
        [Required]
        [StringLength(255)]
        public string Title { get; set; }
        
        public string Message { get; set; }
        
        [StringLength(50)]
        public string NotificationType { get; set; }
        
        [StringLength(50)]
        public string RelatedEntityType { get; set; }
        
        public long? RelatedEntityId { get; set; }
        
        public bool IsRead { get; set; } = false;
        
        public DateTime? ReadAt { get; set; }
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}