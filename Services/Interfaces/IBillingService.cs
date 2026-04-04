using System.Collections.Generic;
using System.Threading.Tasks;
using LawFirmAPI.DTOs;

namespace LawFirmAPI.Services.Interfaces
{
    public interface IBillingService
    {
        Task<IEnumerable<BillListDto>> GetAllBillsAsync(long firmId, string status = null, long? matterId = null);
        Task<BillDetailDto> GetBillByIdAsync(long id, long firmId);
        Task<BillDetailDto> CreateBillAsync(CreateBillDto createBillDto, long firmId, long userId);
        Task<BillDetailDto> UpdateBillAsync(UpdateBillDto updateBillDto, long firmId, long userId);
        Task<bool> DeleteBillAsync(long id, long firmId);
        Task<BillDetailDto> UpdateBillStatusAsync(long id, long statusId, long firmId);
        Task<byte[]> GenerateBillPdfAsync(long id, long firmId);
        Task<bool> SendBillToClientAsync(long id, long firmId);
        Task<PaymentDto> AddPaymentToBillAsync(long billId, CreatePaymentDto createPaymentDto, long firmId, long userId);
        Task<IEnumerable<PaymentDto>> GetBillPaymentsAsync(long billId, long firmId);
        Task<BillingDashboardDto> GetBillingDashboardAsync(long firmId);
        Task<IEnumerable<BillListDto>> GetOverdueBillsAsync(long firmId);
        Task<IEnumerable<BillListDto>> GetBillsDueTodayAsync(long firmId);
        Task<RevenueReportDto> GetRevenueReportAsync(long firmId, string period, int year, int? month = null);
    }
}