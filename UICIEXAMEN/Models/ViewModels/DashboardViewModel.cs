// Models/ViewModels/DashboardViewModel.cs
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Models.ViewModels
{
    public class DashboardViewModel
    {
        public User UtilisateurConnecte { get; set; } = new User();

        // Statistiques générales
        public int NombreProjetsTotal { get; set; }
        public int NombreProjetsEnCours { get; set; }
        public int NombreProjetsTermines { get; set; }
        public int NombreProjetsEnAttente { get; set; }

        // Projets récents
        public List<Projet> ProjetsRecents { get; set; } = new List<Projet>();

        // Projets selon le rôle
        public List<Projet> MesProjets { get; set; } = new List<Projet>();

        // Notifications
        public List<NotificationViewModel> Notifications { get; set; } = new List<NotificationViewModel>();

        // Étapes en retard
        public List<EtapeProjet> EtapesEnRetard { get; set; } = new List<EtapeProjet>();

        // Statistiques financières (pour Admin)
        public decimal BudgetTotalProjets { get; set; }
        public decimal BudgetProjetsenCours { get; set; }
    }
}