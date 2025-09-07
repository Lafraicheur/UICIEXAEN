// Models/ViewModels/EtapeProjetViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace UICIEXAMEN.Models.ViewModels
{
    public class EtapeProjetViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de l'étape est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        [Display(Name = "Nom de l'étape")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "La description ne peut pas dépasser 300 caractères")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "La date de début est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        public DateTime DateDebut { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date de fin prévue")]
        public DateTime? DateFinPrevue { get; set; }

        [Display(Name = "Statut")]
        public StatusEtape Status { get; set; }

        [Required]
        public int ProjetId { get; set; }

        [Display(Name = "Ordre")]
        public int Ordre { get; set; }

        [DataType(DataType.Currency)]
        [Display(Name = "Coût prévu")]
        public decimal? CoutPrevu { get; set; }

        [DataType(DataType.Currency)]
        [Display(Name = "Coût réel")]
        public decimal? CoutReel { get; set; }

        // Pour l'affichage
        public string NomProjet { get; set; } = string.Empty;
        public bool EstEnRetard => DateFinPrevue.HasValue && DateFinPrevue < DateTime.Now && Status != StatusEtape.Termine;
    }
}