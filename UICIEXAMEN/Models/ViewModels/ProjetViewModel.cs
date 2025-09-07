// Models/ViewModels/ProjetViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace UICIEXAMEN.Models.ViewModels
{
    public class ProjetViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du projet est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        [Display(Name = "Nom du projet")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La description ne peut pas dépasser 500 caractères")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "La date de début est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        public DateTime DateDebut { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date de fin prévue")]
        public DateTime? DateFinPrevue { get; set; }

        [Required(ErrorMessage = "Le budget est obligatoire")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le budget doit être supérieur à 0")]
        [DataType(DataType.Currency)]
        [Display(Name = "Budget")]
        public decimal Budget { get; set; }

        [Display(Name = "Statut")]
        public StatusProjet Status { get; set; }

        [Required(ErrorMessage = "Le client est obligatoire")]
        [Display(Name = "Client")]
        public int ClientId { get; set; }

        [Display(Name = "Ingénieur assigné")]
        public int? IngenieurId { get; set; }

        [StringLength(200, ErrorMessage = "L'adresse ne peut pas dépasser 200 caractères")]
        [Display(Name = "Adresse du projet")]
        public string? Adresse { get; set; }

        // Pour les listes déroulantes
        public List<User> Clients { get; set; } = new List<User>();
        public List<User> Ingenieurs { get; set; } = new List<User>();

        // Pour l'affichage
        public string? NomClient { get; set; }
        public string? NomIngenieur { get; set; }
        public List<EtapeProjet> Etapes { get; set; } = new List<EtapeProjet>();
        public List<DocumentProjet> Documents { get; set; } = new List<DocumentProjet>();
        public List<CommentaireProjet> Commentaires { get; set; } = new List<CommentaireProjet>();
    }
}