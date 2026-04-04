using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("BillItems")]
    public class BillItem
    {
        [Key]
        public long Id { get; set; }
        
        public long BillId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal Quantity { get; set; } = 1;
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal UnitPrice { get; set; }
        
        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxRate { get; set; } = 0;
        
        [Column(TypeName = "decimal(5,2)")]
        public decimal DiscountPercentage { get; set; } = 0;
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal Amount => Quantity * UnitPrice;
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal TotalAmount => Amount * (1 - DiscountPercentage / 100) * (1 + TaxRate / 100);
        
        public int? ItemOrder { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("BillId")]
        public virtual Bill Bill { get; set; } = null!;
    }
}