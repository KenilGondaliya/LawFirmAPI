using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("RecentActivities")]
    public class RecentActivity
    {
        [Key]
        public long Id { get; set; }
        
        public long FirmId { get; set; }
        
        public long? UserId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string ActivityType { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string? EntityType { get; set; }
        
        public long? EntityId { get; set; }
        
        [StringLength(255)]
        public string? EntityName { get; set; }
        
        public string? Description { get; set; }
        
        public string? Metadata { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
        
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}