// Services/ISecurityService.cs
namespace UICIEXAMEN.Services
{
    public interface ISecurityService
    {
        string SanitizeInput(string input);
        bool IsValidFileType(string fileName, string[] allowedTypes);
        bool IsSecureFileName(string fileName);
        Task LogAccessAttemptAsync(string? email, string ip, string userAgent, bool success, string? reason = null);
    }
}