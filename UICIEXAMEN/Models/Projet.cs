// Models/Projet.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Models
{
    public enum StatusProjet
    {
        EnAttente = 1,
        EnCours = 2,
        Termine = 3,
        Suspendu = 4
    }

    public class Projet
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime DateDebut { get; set; }

        public DateTime? DateFinPrevue { get; set; }

        public DateTime? DateFinReelle { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Budget { get; set; }

        [Required]
        public StatusProjet Status { get; set; }

        [Required]
        public int ClientId { get; set; }

        public int? IngenieurId { get; set; }

        [StringLength(200)]
        public string? Adresse { get; set; }

        public DateTime DateCreation { get; set; }

        public DateTime? DateModification { get; set; }

        // Navigation properties
        public virtual User Client { get; set; }
        public virtual User? Ingenieur { get; set; }
        public virtual ICollection<EtapeProjet> Etapes { get; set; } = new List<EtapeProjet>();
        public virtual ICollection<DocumentProjet> Documents { get; set; } = new List<DocumentProjet>();
        public virtual ICollection<CommentaireProjet> Commentaires { get; set; } = new List<CommentaireProjet>();
        public virtual ICollection<JournalProjet> JournalEntrees { get; set; } = new List<JournalProjet>();
    }
}