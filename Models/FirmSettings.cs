using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class FirmSettings : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        [StringLength(100)]
        public string Timezone { get; set; } = "UTC";
        
        [StringLength(20)]
        public string DateFormat { get; set; } = "YYYY-MM-DD";
        
        [StringLength(20)]
        public string TimeFormat { get; set; } = "24H";
        
        [StringLength(3)]
        public string Currency { get; set; } = "USD";
        
        public DateTime? FiscalYearStart { get; set; }
        
        public string? BusinessHours { get; set; } = "{}"; // Default empty JSON
        
        public string? EmailSignature { get; set; } = ""; // Default empty string

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
    }
}