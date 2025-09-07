// Models/LogAcces.cs
using System.ComponentModel.DataAnnotations;

namespace UICIEXAMEN.Models
{
    public class LogAcces
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        [StringLength(100)]
        public string? EmailTentative { get; set; }

        [Required]
        [StringLength(45)]
        public string AdresseIP { get; set; }

        [Required]
        [StringLength(500)]
        public string UserAgent { get; set; }

        public DateTime DateTentative { get; set; }

        public bool Succes { get; set; }

        [StringLength(200)]
        public string? RaisonEchec { get; set; }

        // Navigation property
        public virtual User? User { get; set; }
    }
}