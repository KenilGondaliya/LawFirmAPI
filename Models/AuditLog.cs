using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("AuditLogs")]
    public class AuditLog
    {
        [Key]
        public long Id { get; set; }
        
        public long? UserId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Action { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string? EntityType { get; set; }
        
        public long? EntityId { get; set; }
        
        public string? OldValues { get; set; }
        
        public string? NewValues { get; set; }
        
        [StringLength(45)]
        public string? IpAddress { get; set; }
        
        public string? UserAgent { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}