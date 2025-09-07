// Services/IDocumentService.cs
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Services
{
    public interface IDocumentService
    {
        Task<List<DocumentProjet>> GetByProjetAsync(int projetId);
        Task<DocumentProjet?> GetByIdAsync(int id);
        Task<bool> UploadAsync(IFormFile file, int projetId, int userId, TypeDocument type, string? description = null);
        Task<bool> DeleteAsync(int id, int userId);
        Task<(byte[] fileData, string contentType, string fileName)?> DownloadAsync(int id);
        bool IsValidFileType(string fileName);
        long GetMaxFileSize();
    }
}