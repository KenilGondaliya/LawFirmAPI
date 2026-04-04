using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("Bills")]
    public class Bill : BaseEntity
    {
        public long FirmId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string BillNumber { get; set; } = string.Empty;
        
        public long MatterId { get; set; }
        
        public long ContactId { get; set; }
        
        public long StatusId { get; set; }
        
        public DateTime BillDate { get; set; }
        
        public DateTime DueDate { get; set; }
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal Subtotal { get; set; } = 0;
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal TaxAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal DiscountAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal TotalAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal PaidAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal BalanceDue => TotalAmount - PaidAmount;
        
        [StringLength(3)]
        public string Currency { get; set; } = "USD";
        
        public string? Notes { get; set; }
        
        public string? Terms { get; set; }
        
        public bool IsRecurring { get; set; } = false;
        
        public string? RecurrencePattern { get; set; }
        
        public DateTime? SentAt { get; set; }
        
        public DateTime? PaidAt { get; set; }
        
        public long CreatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
        
        [ForeignKey("MatterId")]
        public virtual Matter Matter { get; set; } = null!;
        
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; } = null!;
        
        [ForeignKey("StatusId")]
        public virtual BillStatus Status { get; set; } = null!;
        
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; } = null!;
        
        public virtual ICollection<BillItem> BillItems { get; set; } = new List<BillItem>();
        
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}