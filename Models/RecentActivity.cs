using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class RecentActivity : BaseEntity
    {
        public long FirmId { get; set; }

        public long? UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string ActivityType { get; set; }

        [StringLength(50)]
        public string EntityType { get; set; }

        [StringLength(255)]
        public string? EntityName { get; set; }

        public long? EntityId { get; set; }

        public string Description { get; set; }

        // Metadata property removed completely

        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}