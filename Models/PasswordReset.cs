using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class PasswordReset : BaseEntity
    {
        public long UserId { get; set; }

        public string Token { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime? UsedAt { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}