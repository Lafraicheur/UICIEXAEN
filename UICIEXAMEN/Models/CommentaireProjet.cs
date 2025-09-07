// Models/CommentaireProjet.cs
using System.ComponentModel.DataAnnotations;

namespace UICIEXAMEN.Models
{
    public class CommentaireProjet
    {
        public int Id { get; set; }

        [Required]
        [StringLength(1000)]
        public string Contenu { get; set; }

        [Required]
        public int ProjetId { get; set; }

        [Required]
        public int AuteurId { get; set; }

        public DateTime DateCreation { get; set; }

        public DateTime? DateModification { get; set; }

        public bool EstSupprime { get; set; } = false;

        // Navigation properties
        public virtual Projet Projet { get; set; }
        public virtual User Auteur { get; set; }
    }
}