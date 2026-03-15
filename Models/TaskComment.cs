using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class TaskComment : BaseEntity
    {
        [Required]
        public long TaskId { get; set; }
        
        [Required]
        public long UserId { get; set; }
        
        [Required]
        public string Comment { get; set; }
        
        // Navigation properties
        [ForeignKey("TaskId")]
        public virtual Task Task { get; set; }
        
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}