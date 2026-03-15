using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Bill : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string BillNumber { get; set; }
        
        [Required]
        public long MatterId { get; set; }
        
        [Required]
        public long ContactId { get; set; }
        
        [Required]
        public long StatusId { get; set; }
        
        [Required]
        public DateTime BillDate { get; set; }
        
        [Required]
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
        
        [StringLength(3)]
        public string Currency { get; set; } = "USD";
        
        public string Notes { get; set; }
        
        public string Terms { get; set; }
        
        public bool IsRecurring { get; set; } = false;
        
        public DateTime? SentAt { get; set; }
        
        public DateTime? PaidAt { get; set; }
        
        [Required]
        public long CreatedBy { get; set; }
        
        // Computed property
        [NotMapped]
        public decimal BalanceDue => TotalAmount - PaidAmount;
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }
        
        [ForeignKey("MatterId")]
        public virtual Matter Matter { get; set; }
        
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; }
        
        [ForeignKey("StatusId")]
        public virtual BillStatus Status { get; set; }
        
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; }
        
        public virtual ICollection<BillItem> BillItems { get; set; }
        public virtual ICollection<Payment> Payments { get; set; }
    }
}