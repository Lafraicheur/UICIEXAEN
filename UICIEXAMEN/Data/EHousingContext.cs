// Data/EHousingContext.cs
using Microsoft.EntityFrameworkCore;
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Data
{
    public class EHousingContext : DbContext
    {
        public EHousingContext(DbContextOptions<EHousingContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Projet> Projets { get; set; }
        public DbSet<EtapeProjet> EtapesProjets { get; set; }
        public DbSet<DocumentProjet> DocumentsProjets { get; set; }
        public DbSet<CommentaireProjet> CommentairesProjets { get; set; }
        public DbSet<JournalProjet> JournalProjets { get; set; }
        public DbSet<LogAcces> LogsAcces { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.DateCreation).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.EstActif).HasDefaultValue(true);
            });

            // Configuration Projet
            modelBuilder.Entity<Projet>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DateCreation).HasDefaultValueSql("GETDATE()");

                // Relations
                entity.HasOne(p => p.Client)
                      .WithMany(u => u.Projets)
                      .HasForeignKey(p => p.ClientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Ingenieur)
                      .WithMany()
                      .HasForeignKey(p => p.IngenieurId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configuration EtapeProjet
            modelBuilder.Entity<EtapeProjet>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.Projet)
                      .WithMany(p => p.Etapes)
                      .HasForeignKey(e => e.ProjetId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuration DocumentProjet
            modelBuilder.Entity<DocumentProjet>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DateUpload).HasDefaultValueSql("GETDATE()");

                entity.HasOne(d => d.Projet)
                      .WithMany(p => p.Documents)
                      .HasForeignKey(d => d.ProjetId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.UploadPar)
                      .WithMany()
                      .HasForeignKey(d => d.UploadParId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuration CommentaireProjet
            modelBuilder.Entity<CommentaireProjet>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DateCreation).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.EstSupprime).HasDefaultValue(false);

                entity.HasOne(c => c.Projet)
                      .WithMany(p => p.Commentaires)
                      .HasForeignKey(c => c.ProjetId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.Auteur)
                      .WithMany(u => u.Commentaires)
                      .HasForeignKey(c => c.AuteurId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuration JournalProjet
            modelBuilder.Entity<JournalProjet>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DateAction).HasDefaultValueSql("GETDATE()");

                entity.HasOne(j => j.Projet)
                      .WithMany(p => p.JournalEntrees)
                      .HasForeignKey(j => j.ProjetId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(j => j.User)
                      .WithMany()
                      .HasForeignKey(j => j.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuration LogAcces
            modelBuilder.Entity<LogAcces>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DateTentative).HasDefaultValueSql("GETDATE()");

                entity.HasOne(l => l.User)
                      .WithMany(u => u.LogsAcces)
                      .HasForeignKey(l => l.UserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Données de test (Seed Data)
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Utilisateur Admin par défaut
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Nom = "Admin",
                    Prenom = "Système",
                    Email = "admin@ehousing.com",
                    MotDePasse = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    Role = UserRole.Admin,
                    DateCreation = DateTime.Now,
                    EstActif = true,
                    Telephone = "0000000000"
                }
            );

            // Étapes types pour les projets
            var etapesTypes = new[]
            {
                "Étude de faisabilité",
                "Conception architecturale",
                "Demande de permis",
                "Préparation du terrain",
                "Fondations",
                "Structure (R+1)",
                "Murs et cloisons",
                "Toiture",
                "Plomberie",
                "Électricité",
                "Isolation",
                "Finitions intérieures",
                "Finitions extérieures",
                "Aménagements extérieurs",
                "Réception des travaux"
            };
        }
    }
}