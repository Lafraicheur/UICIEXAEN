// Models/User.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Models
{
    public enum UserRole
    {
        Client = 1,
        Ingenieur = 2,
        Admin = 3
    }

    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nom { get; set; }

        [Required]
        [StringLength(50)]
        public string Prenom { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string MotDePasse { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public DateTime DateCreation { get; set; }

        public bool EstActif { get; set; } = true;

        [StringLength(50)]
        public string? Telephone { get; set; }

        // Navigation properties
        public virtual ICollection<Projet> Projets { get; set; } = new List<Projet>();
        public virtual ICollection<CommentaireProjet> Commentaires { get; set; } = new List<CommentaireProjet>();
        public virtual ICollection<LogAcces> LogsAcces { get; set; } = new List<LogAcces>();
    }
}