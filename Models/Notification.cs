using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        public long Id { get; set; }
        
        public long UserId { get; set; }
        
        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;
        
        public string? Message { get; set; }
        
        [StringLength(50)]
        public string? NotificationType { get; set; }
        
        [StringLength(50)]
        public string? RelatedEntityType { get; set; }
        
        public long? RelatedEntityId { get; set; }
        
        public bool IsRead { get; set; } = false;
        
        public DateTime? ReadAt { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}