using System.Collections.Generic;
using System.Threading.Tasks;
using LawFirmAPI.DTOs;

namespace LawFirmAPI.Services.Interfaces
{
    public interface IMatterService
    {
        Task<IEnumerable<MatterListDto>> GetAllMattersAsync(long firmId, string status = null, string search = null);
        Task<MatterDetailDto> GetMatterByIdAsync(long id, long firmId);
        Task<MatterDetailDto> CreateMatterAsync(CreateMatterDto createMatterDto, long firmId, long userId);
        Task<MatterDetailDto> UpdateMatterAsync(UpdateMatterDto updateMatterDto, long firmId, long userId);
        Task<bool> DeleteMatterAsync(long id, long firmId);
        Task<MatterDetailDto> UpdateMatterStatusAsync(long id, string status, long firmId);
        Task<IEnumerable<MatterListDto>> GetMattersByTypeAsync(long typeId, long firmId);
        Task<IEnumerable<MatterListDto>> GetOpenMattersAsync(long firmId);
        Task<IEnumerable<MatterListDto>> GetPendingMattersAsync(long firmId);
        Task<IEnumerable<MatterListDto>> GetClosedMattersAsync(long firmId);
        Task<MatterStatsDto> GetMatterStatsAsync(long firmId);
    }
}