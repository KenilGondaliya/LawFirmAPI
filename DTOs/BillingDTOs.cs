using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    public class BillListDto
    {
        public long Id { get; set; }
        public string BillNumber { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string MatterTitle { get; set; } = string.Empty;
        public DateTime BillDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceDue { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsOverdue { get; set; }
    }

    public class BillDetailDto : BillListDto
    {
        public long MatterId { get; set; }
        public long ContactId { get; set; }
        public string? Notes { get; set; }
        public string? Terms { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public string Currency { get; set; } = "USD";
        public List<BillItemDto> Items { get; set; } = new();
        public List<PaymentDto> Payments { get; set; } = new();
    }

    public class CreateBillDto
    {
        [Required]
        public long MatterId { get; set; }

        [Required]
        public long ContactId { get; set; }

        [Required]
        public DateTime BillDate { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public string? Notes { get; set; }
        public string? Terms { get; set; }
        public string Currency { get; set; } = "USD";
        public List<CreateBillItemDto> Items { get; set; } = new();
    }

    public class UpdateBillDto
    {
        public long Id { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Notes { get; set; }
        public string? Terms { get; set; }
        public long? StatusId { get; set; }
    }

    public class BillItemDto
    {
        public long Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
        public decimal TaxRate { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class CreateBillItemDto
    {
        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Quantity { get; set; } = 1;

        [Required]
        public decimal UnitPrice { get; set; }

        public decimal TaxRate { get; set; } = 0;
        public decimal DiscountPercentage { get; set; } = 0;
    }

    public class PaymentDto
    {
        public long Id { get; set; }
        public string PaymentNumber { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string? ReferenceNumber { get; set; }
        public string? Notes { get; set; }
        public string? ReceivedByName { get; set; }
    }

    public class CreatePaymentDto
    {
        [Required]
        public DateTime PaymentDate { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = string.Empty;

        public string? ReferenceNumber { get; set; }
        public string? Notes { get; set; }
    }

    public class BillingDashboardDto
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalOutstanding { get; set; }
        public decimal TotalOverdue { get; set; }
        public int TotalBills { get; set; }
        public int PaidBills { get; set; }
        public int UnpaidBills { get; set; }
        public int OverdueBills { get; set; }
        public List<MonthlyRevenueDto> MonthlyRevenue { get; set; } = new();
    }

    public class MonthlyRevenueDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
    }

    public class RevenueReportDto
    {
        public string Period { get; set; } = string.Empty;
        public decimal TotalRevenue { get; set; }
        public List<RevenueBreakdownDto> Breakdown { get; set; } = new();
    }

    public class RevenueBreakdownDto
    {
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}