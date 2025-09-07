// Helpers/DateHelper.cs
namespace UICIEXAMEN.Helpers
{
    public static class DateHelper
    {
        public static string GetRelativeTime(DateTime dateTime)
        {
            var timeSpan = DateTime.Now - dateTime;

            if (timeSpan.TotalDays > 365)
                return $"il y a {(int)(timeSpan.TotalDays / 365)} an(s)";

            if (timeSpan.TotalDays > 30)
                return $"il y a {(int)(timeSpan.TotalDays / 30)} mois";

            if (timeSpan.TotalDays > 1)
                return $"il y a {(int)timeSpan.TotalDays} jour(s)";

            if (timeSpan.TotalHours > 1)
                return $"il y a {(int)timeSpan.TotalHours} heure(s)";

            if (timeSpan.TotalMinutes > 1)
                return $"il y a {(int)timeSpan.TotalMinutes} minute(s)";

            return "à l'instant";
        }

        public static string GetStatusBadgeClass(DateTime? dateFinPrevue, bool estTermine)
        {
            if (estTermine)
                return "badge bg-success";

            if (!dateFinPrevue.HasValue)
                return "badge bg-secondary";

            var jours = (dateFinPrevue.Value.Date - DateTime.Now.Date).Days;

            return jours switch
            {
                < 0 => "badge bg-danger", // En retard
                <= 3 => "badge bg-warning", // Urgent
                _ => "badge bg-primary" // Normal
            };
        }

        public static string GetDelaiText(DateTime? dateFinPrevue, bool estTermine)
        {
            if (estTermine)
                return "Terminé";

            if (!dateFinPrevue.HasValue)
                return "Pas de date limite";

            var jours = (dateFinPrevue.Value.Date - DateTime.Now.Date).Days;

            return jours switch
            {
                < 0 => $"En retard de {Math.Abs(jours)} jour(s)",
                0 => "Aujourd'hui",
                1 => "Demain",
                <= 7 => $"Dans {jours} jour(s)",
                _ => dateFinPrevue.Value.ToString("dd/MM/yyyy")
            };
        }

        public static double GetProgressPercentage(DateTime dateDebut, DateTime? dateFinPrevue, DateTime? dateFinReelle, bool estTermine)
        {
            if (estTermine && dateFinReelle.HasValue)
                return 100;

            if (!dateFinPrevue.HasValue)
                return 0;

            var totalDuration = (dateFinPrevue.Value - dateDebut).TotalDays;
            if (totalDuration <= 0)
                return 0;

            var elapsed = (DateTime.Now - dateDebut).TotalDays;
            var progress = (elapsed / totalDuration) * 100;

            return Math.Max(0, Math.Min(100, progress));
        }
    }
}