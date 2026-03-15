using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    // Bill List DTO
    public class BillListDto
    {
        public long Id { get; set; }
        public string BillNumber { get; set; }
        public DateTime BillDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceDue { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public string MatterName { get; set; }
        public long MatterId { get; set; }
        public string ClientName { get; set; }
        public long ClientId { get; set; }
        public string Currency { get; set; }
    }

    // Bill Detail DTO
    public class BillDetailDto : BillListDto
    {
        public string Notes { get; set; }
        public string Terms { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public long StatusId { get; set; }
        public bool IsRecurring { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? PaidAt { get; set; }
        public long CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<BillItemDto> Items { get; set; }
        public List<PaymentDto> Payments { get; set; }
    }

    // Create Bill DTO
    public class CreateBillDto
    {
        [Required]
        public long MatterId { get; set; }

        [Required]
        public long ContactId { get; set; }

        [Required]
        public DateTime BillDate { get; set; } = DateTime.Today;

        [Required]
        public DateTime DueDate { get; set; }

        public string Notes { get; set; }
        public string Terms { get; set; }

        [Required]
        public List<CreateBillItemDto> Items { get; set; }
    }

    // Bill Item DTO
    public class BillItemDto
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TaxRate { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal Amount { get; set; }
        public decimal TotalAmount { get; set; }
        public int ItemOrder { get; set; }
    }

    public class CreateBillItemDto
    {
        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        public decimal Quantity { get; set; } = 1;

        [Required]
        public decimal UnitPrice { get; set; }

        public decimal TaxRate { get; set; } = 0;
        public decimal DiscountPercentage { get; set; } = 0;
    }

    // Payment DTO
    public class PaymentDto
    {
        public long Id { get; set; }
        public string PaymentNumber { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }
        public string ReceivedByName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreatePaymentDto
    {
        [Required]
        public long BillId { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.Today;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }
    }

    // Update Bill Status DTO
    public class UpdateBillStatusDto
    {
        [Required]
        public long StatusId { get; set; }
    }
}