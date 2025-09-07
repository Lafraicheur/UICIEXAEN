// Models/ViewModels/NotificationViewModel.cs
namespace UICIEXAMEN.Models.ViewModels
{
    public enum TypeNotification
    {
        Info = 1,
        Warning = 2,
        Error = 3,
        Success = 4
    }

    public class NotificationViewModel
    {
        public string Titre { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public TypeNotification Type { get; set; }
        public DateTime DateCreation { get; set; }
        public bool EstLue { get; set; }
        public string? Url { get; set; }
    }
}