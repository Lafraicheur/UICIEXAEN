// Models/JournalProjet.cs
using System.ComponentModel.DataAnnotations;

namespace UICIEXAMEN.Models
{
    public enum TypeAction
    {
        Creation = 1,
        Modification = 2,
        Suppression = 3,
        ChangeStatut = 4,
        AjoutDocument = 5,
        AjoutCommentaire = 6
    }

    public class JournalProjet
    {
        public int Id { get; set; }

        [Required]
        public int ProjetId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public TypeAction Action { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        public DateTime DateAction { get; set; }

        [StringLength(1000)]
        public string? AncienneValeur { get; set; }

        [StringLength(1000)]
        public string? NouvelleValeur { get; set; }

        // Navigation properties
        public virtual Projet Projet { get; set; }
        public virtual User User { get; set; }
    }
}