using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using LawFirmAPI.DTOs;

namespace LawFirmAPI.Services.Interfaces
{
    public interface IDocumentService
    {
        Task<IEnumerable<DocumentListDto>> GetAllDocumentsAsync(long firmId, long? folderId = null, string search = null);
        Task<DocumentDetailDto> GetDocumentByIdAsync(long id, long firmId);
        Task<DocumentDetailDto> UploadDocumentAsync(IFormFile file, CreateDocumentDto createDocumentDto, long firmId, long userId);
        Task<DocumentDetailDto> UpdateDocumentAsync(UpdateDocumentDto updateDocumentDto, long firmId, long userId);
        Task<bool> DeleteDocumentAsync(long id, long firmId);
        Task<byte[]> DownloadDocumentAsync(long id, long firmId);
        Task<DocumentDetailDto> CreateDocumentVersionAsync(long id, IFormFile file, string changeSummary, long firmId, long userId);
        Task<IEnumerable<DocumentVersionDto>> GetDocumentVersionsAsync(long id, long firmId);
        Task<bool> ShareDocumentAsync(long id, DocumentShareDto shareDto, long firmId, long userId);
        Task<bool> RemoveDocumentShareAsync(long id, long sharedWithUserId, long firmId);
        Task<IEnumerable<DocumentListDto>> GetDocumentsByTypeAsync(long typeId, long firmId);
        Task<DocumentSummaryDto> SummarizeDocumentAsync(long id, long firmId);
    }
}