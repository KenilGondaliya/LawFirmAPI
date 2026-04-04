using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("UserPreferences")]
    public class UserPreference
    {
        [Key]
        public long Id { get; set; }
        
        public long UserId { get; set; }
        
        [StringLength(50)]
        public string Theme { get; set; } = "light";
        
        [StringLength(10)]
        public string Language { get; set; } = "en";
        
        public bool NotificationsEnabled { get; set; } = true;
        
        public bool EmailNotifications { get; set; } = true;
        
        public bool PushNotifications { get; set; } = true;
        
        [StringLength(20)]
        public string CalendarView { get; set; } = "month";
        
        public string? DashboardLayout { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}