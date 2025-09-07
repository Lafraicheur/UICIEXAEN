// Models/ViewModels/ChangePasswordViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace UICIEXAMEN.Models.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "L'ancien mot de passe est obligatoire")]
        [DataType(DataType.Password)]
        [Display(Name = "Ancien mot de passe")]
        public string AncienMotDePasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nouveau mot de passe est obligatoire")]
        [StringLength(100, ErrorMessage = "Le mot de passe doit contenir au moins {2} caractères.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Nouveau mot de passe")]
        public string NouveauMotDePasse { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirmer le nouveau mot de passe")]
        [Compare("NouveauMotDePasse", ErrorMessage = "Le nouveau mot de passe et sa confirmation ne correspondent pas.")]
        public string ConfirmerNouveauMotDePasse { get; set; } = string.Empty;
    }
}