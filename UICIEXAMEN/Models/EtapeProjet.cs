// Models/EtapeProjet.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UICIEXAMEN.Models
{
    public enum StatusEtape
    {
        EnAttente = 1,
        EnCours = 2,
        Termine = 3
    }

    public class EtapeProjet
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }

        [Required]
        public DateTime DateDebut { get; set; }

        public DateTime? DateFinPrevue { get; set; }

        public DateTime? DateFinReelle { get; set; }

        [Required]
        public StatusEtape Status { get; set; }

        [Required]
        public int ProjetId { get; set; }

        public int Ordre { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CoutPrevu { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CoutReel { get; set; }

        // Navigation property
        public virtual Projet Projet { get; set; }
    }
}