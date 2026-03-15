using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class UserPreference : BaseEntity
    {
        [Required]
        public long UserId { get; set; }
        
        [StringLength(50)]
        public string Theme { get; set; } = "light";
        
        [StringLength(10)]
        public string Language { get; set; } = "en";
        
        public bool NotificationsEnabled { get; set; } = true;
        
        public bool EmailNotifications { get; set; } = true;
        
        public string DashboardLayout { get; set; } // JSON
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}