using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("MatterTimeline")]
    public class MatterTimeline
    {
        [Key]
        public long Id { get; set; }
        
        public long MatterId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string EventType { get; set; } = string.Empty;
        
        public DateTime EventDate { get; set; }
        
        public string? Description { get; set; }
        
        public long? UserId { get; set; }
        
        public string? Metadata { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("MatterId")]
        public virtual Matter Matter { get; set; } = null!;
        
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}