// Helpers/FileHelper.cs
namespace UICIEXAMEN.Helpers
{
    public static class FileHelper
    {
        public static string GetFileIcon(string fileName)
        {
            var extension = Path.GetExtension(fileName)?.ToLower();
            return extension switch
            {
                ".pdf" => "fa-file-pdf",
                ".doc" or ".docx" => "fa-file-word",
                ".jpg" or ".jpeg" or ".png" or ".gif" => "fa-file-image",
                ".xls" or ".xlsx" => "fa-file-excel",
                ".zip" or ".rar" => "fa-file-archive",
                _ => "fa-file"
            };
        }

        public static string FormatFileSize(long bytes)
        {
            const int unit = 1024;
            if (bytes < unit) return $"{bytes} B";

            int exp = (int)(Math.Log(bytes) / Math.Log(unit));
            string pre = "KMGTPE"[exp - 1].ToString();
            return $"{bytes / Math.Pow(unit, exp):##.##} {pre}B";
        }

        public static bool IsImageFile(string fileName)
        {
            var extension = Path.GetExtension(fileName)?.ToLower();
            return extension is ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp";
        }

        public static string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName)?.ToLower();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".zip" => "application/zip",
                _ => "application/octet-stream"
            };
        }
    }
}