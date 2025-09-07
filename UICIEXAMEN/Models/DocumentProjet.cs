// Models/DocumentProjet.cs
using System.ComponentModel.DataAnnotations;

namespace UICIEXAMEN.Models
{
    public enum TypeDocument
    {
        Plan = 1,
        Photo = 2,
        Devis = 3,
        Contrat = 4,
        Autre = 5
    }

    public class DocumentProjet
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string NomFichier { get; set; }

        [Required]
        [StringLength(500)]
        public string CheminFichier { get; set; }

        [Required]
        public TypeDocument Type { get; set; }

        [Required]
        public int ProjetId { get; set; }

        [Required]
        public int UploadParId { get; set; }

        public DateTime DateUpload { get; set; }

        public long TailleFichier { get; set; }

        [StringLength(100)]
        public string? TypeMime { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }

        // Navigation properties
        public virtual Projet Projet { get; set; }
        public virtual User UploadPar { get; set; }
    }
}