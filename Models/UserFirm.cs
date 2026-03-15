using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class UserFirm
    {
        public long UserId { get; set; }
        public long FirmId { get; set; }
        public bool IsPrimary { get; set; } = false;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }
    }
}