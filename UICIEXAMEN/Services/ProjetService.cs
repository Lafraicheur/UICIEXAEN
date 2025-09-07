// Services/ProjetService.cs
using Microsoft.EntityFrameworkCore;
using UICIEXAMEN.Data;
using UICIEXAMEN.Models;
using UICIEXAMEN.Models.ViewModels;

namespace UICIEXAMEN.Services
{
    public class ProjetService : IProjetService
    {
        private readonly EHousingContext _context;
        private readonly ILogService _logService;

        public ProjetService(EHousingContext context, ILogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public async Task<List<Projet>> GetAllAsync()
        {
            return await _context.Projets
                .Include(p => p.Client)
                .Include(p => p.Ingenieur)
                .Include(p => p.Etapes)
                .OrderByDescending(p => p.DateCreation)
                .ToListAsync();
        }

        public async Task<List<Projet>> GetByUserAsync(int userId, UserRole role)
        {
            var query = _context.Projets
                .Include(p => p.Client)
                .Include(p => p.Ingenieur)
                .Include(p => p.Etapes)
                .AsQueryable();

            switch (role)
            {
                case UserRole.Client:
                    query = query.Where(p => p.ClientId == userId);
                    break;
                case UserRole.Ingenieur:
                    query = query.Where(p => p.IngenieurId == userId);
                    break;
                case UserRole.Admin:
                    // Admin voit tous les projets
                    break;
            }

            return await query.OrderByDescending(p => p.DateCreation).ToListAsync();
        }

        public async Task<Projet?> GetByIdAsync(int id)
        {
            return await _context.Projets
                .Include(p => p.Client)
                .Include(p => p.Ingenieur)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Projet?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Projets
                .Include(p => p.Client)
                .Include(p => p.Ingenieur)
                .Include(p => p.Etapes.OrderBy(e => e.Ordre))
                .Include(p => p.Documents.OrderByDescending(d => d.DateUpload))
                    .ThenInclude(d => d.UploadPar)
                .Include(p => p.Commentaires.Where(c => !c.EstSupprime).OrderByDescending(c => c.DateCreation))
                    .ThenInclude(c => c.Auteur)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> CreateAsync(Projet projet, int userId)
        {
            try
            {
                projet.DateCreation = DateTime.Now;
                _context.Projets.Add(projet);
                await _context.SaveChangesAsync();

                // Log de l'action
                await _logService.LogActionAsync(projet.Id, userId, TypeAction.Creation,
                    $"Création du projet '{projet.Nom}'");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur CreateAsync: {ex.Message}");
                return false;
            }
        }

        private async Task CreateDefaultEtapesAsync(int projetId)
        {
            try
            {
                var etapesDefaut = new List<EtapeProjet>
        {
            new EtapeProjet { ProjetId = projetId, Nom = "Étude de faisabilité", Ordre = 1, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now },
            new EtapeProjet { ProjetId = projetId, Nom = "Conception architecturale", Ordre = 2, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(7) },
            new EtapeProjet { ProjetId = projetId, Nom = "Demande de permis", Ordre = 3, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(14) },
            new EtapeProjet { ProjetId = projetId, Nom = "Préparation du terrain", Ordre = 4, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(30) },
            new EtapeProjet { ProjetId = projetId, Nom = "Fondations", Ordre = 5, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(45) },
            new EtapeProjet { ProjetId = projetId, Nom = "Structure (R+1)", Ordre = 6, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(60) },
            new EtapeProjet { ProjetId = projetId, Nom = "Murs et cloisons", Ordre = 7, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(90) },
            new EtapeProjet { ProjetId = projetId, Nom = "Toiture", Ordre = 8, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(105) },
            new EtapeProjet { ProjetId = projetId, Nom = "Plomberie", Ordre = 9, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(120) },
            new EtapeProjet { ProjetId = projetId, Nom = "Électricité", Ordre = 10, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(135) },
            new EtapeProjet { ProjetId = projetId, Nom = "Isolation", Ordre = 11, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(150) },
            new EtapeProjet { ProjetId = projetId, Nom = "Finitions intérieures", Ordre = 12, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(165) },
            new EtapeProjet { ProjetId = projetId, Nom = "Finitions extérieures", Ordre = 13, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(180) },
            new EtapeProjet { ProjetId = projetId, Nom = "Aménagements extérieurs", Ordre = 14, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(195) },
            new EtapeProjet { ProjetId = projetId, Nom = "Réception des travaux", Ordre = 15, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(210) }
        };

                _context.EtapesProjets.AddRange(etapesDefaut);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur CreateDefaultEtapesAsync: {ex.Message}");
            }
        }

        public async Task<bool> UpdateAsync(Projet projet, int userId)
        {
            try
            {
                var existingProjet = await _context.Projets.FindAsync(projet.Id);
                if (existingProjet == null) return false;

                // Sauvegarder l'ancien statut pour le log
                var ancienStatus = existingProjet.Status;

                // Mettre à jour les propriétés
                existingProjet.Nom = projet.Nom;
                existingProjet.Description = projet.Description;
                existingProjet.DateDebut = projet.DateDebut;
                existingProjet.DateFinPrevue = projet.DateFinPrevue;
                existingProjet.Budget = projet.Budget;
                existingProjet.Status = projet.Status;
                existingProjet.ClientId = projet.ClientId;
                existingProjet.IngenieurId = projet.IngenieurId;
                existingProjet.Adresse = projet.Adresse;
                existingProjet.DateModification = DateTime.Now;

                // Sauvegarder les changements
                await _context.SaveChangesAsync();

                // Log des modifications importantes
                if (ancienStatus != projet.Status)
                {
                    await _logService.LogActionAsync(projet.Id, userId, TypeAction.ChangeStatut,
                        $"Changement du statut du projet",
                        ancienStatus.ToString(),
                        projet.Status.ToString());
                }
                else
                {
                    await _logService.LogActionAsync(projet.Id, userId, TypeAction.Modification,
                        $"Modification du projet '{projet.Nom}'");
                }

                return true;
            }
            catch (Exception ex)
            {
                // Log de l'erreur pour debugging
                Console.WriteLine($"Erreur lors de la mise à jour du projet: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            try
            {
                var projet = await GetByIdAsync(id);
                if (projet == null) return false;

                _context.Projets.Remove(projet);
                await _context.SaveChangesAsync();

                await _logService.LogActionAsync(id, userId, TypeAction.Suppression,
                    $"Suppression du projet '{projet.Nom}'");

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<EtapeProjet>> GetEtapesAsync(int projetId)
        {
            return await _context.EtapesProjets
                .Where(e => e.ProjetId == projetId)
                .OrderBy(e => e.Ordre)
                .ToListAsync();
        }


        public async Task<List<Projet>> GetProjetsEnRetardAsync()
        {
            var today = DateTime.Now.Date;
            return await _context.Projets
                .Include(p => p.Client)
                .Include(p => p.Ingenieur)
                .Where(p => p.Status == StatusProjet.EnCours &&
                           p.DateFinPrevue.HasValue &&
                           p.DateFinPrevue.Value < today)
                .ToListAsync();
        }

        public async Task<bool> AddEtapeAsync(EtapeProjet etape, int userId)
        {
            try
            {
                // Définir l'ordre automatiquement
                var maxOrdre = await _context.EtapesProjets
                    .Where(e => e.ProjetId == etape.ProjetId)
                    .MaxAsync(e => (int?)e.Ordre) ?? 0;

                etape.Ordre = maxOrdre + 1;

                _context.EtapesProjets.Add(etape);
                await _context.SaveChangesAsync();

                await _logService.LogActionAsync(etape.ProjetId, userId, TypeAction.Creation,
                    $"Ajout de l'étape '{etape.Nom}'");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur AddEtapeAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateEtapeAsync(EtapeProjet etape, int userId)
        {
            try
            {
                _context.EtapesProjets.Update(etape);
                await _context.SaveChangesAsync();

                await _logService.LogActionAsync(etape.ProjetId, userId, TypeAction.Modification,
                    $"Modification de l'étape '{etape.Nom}'");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur UpdateEtapeAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateEtapeStatusAsync(int etapeId, StatusEtape status, int userId)
        {
            try
            {
                var etape = await _context.EtapesProjets.FindAsync(etapeId);
                if (etape == null) return false;

                var ancienStatus = etape.Status;
                etape.Status = status;

                if (status == StatusEtape.Termine && etape.DateFinReelle == null)
                {
                    etape.DateFinReelle = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                await _logService.LogActionAsync(etape.ProjetId, userId, TypeAction.ChangeStatut,
                    $"Changement du statut de l'étape '{etape.Nom}'",
                    ancienStatus.ToString(),
                    status.ToString());

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur UpdateEtapeStatusAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync(int userId, UserRole role)
        {
            var dashboard = new DashboardViewModel();

            // Récupérer l'utilisateur connecté
            dashboard.UtilisateurConnecte = await _context.Users.FindAsync(userId) ?? new User();

            // Projets selon le rôle
            dashboard.MesProjets = await GetByUserAsync(userId, role);

            if (role == UserRole.Admin)
            {
                // Statistiques globales pour Admin
                dashboard.NombreProjetsTotal = await _context.Projets.CountAsync();
                dashboard.NombreProjetsEnCours = await _context.Projets.CountAsync(p => p.Status == StatusProjet.EnCours);
                dashboard.NombreProjetsTermines = await _context.Projets.CountAsync(p => p.Status == StatusProjet.Termine);
                dashboard.NombreProjetsEnAttente = await _context.Projets.CountAsync(p => p.Status == StatusProjet.EnAttente);

                dashboard.ProjetsRecents = await _context.Projets
                    .Include(p => p.Client)
                    .Include(p => p.Ingenieur)
                    .OrderByDescending(p => p.DateCreation)
                    .Take(5)
                    .ToListAsync();

                dashboard.BudgetTotalProjets = await _context.Projets.SumAsync(p => p.Budget);
                dashboard.BudgetProjetsenCours = await _context.Projets
                    .Where(p => p.Status == StatusProjet.EnCours)
                    .SumAsync(p => p.Budget);
            }
            else
            {
                // Statistiques personnelles
                dashboard.NombreProjetsTotal = dashboard.MesProjets.Count;
                dashboard.NombreProjetsEnCours = dashboard.MesProjets.Count(p => p.Status == StatusProjet.EnCours);
                dashboard.NombreProjetsTermines = dashboard.MesProjets.Count(p => p.Status == StatusProjet.Termine);
                dashboard.NombreProjetsEnAttente = dashboard.MesProjets.Count(p => p.Status == StatusProjet.EnAttente);

                dashboard.ProjetsRecents = dashboard.MesProjets.Take(5).ToList();
            }

            // Étapes en retard
            var today = DateTime.Now.Date;
            dashboard.EtapesEnRetard = await _context.EtapesProjets
                .Include(e => e.Projet)
                .Where(e => e.DateFinPrevue.HasValue &&
                           e.DateFinPrevue.Value < today &&
                           e.Status != StatusEtape.Termine &&
                           (role == UserRole.Admin ||
                            e.Projet.ClientId == userId ||
                            e.Projet.IngenieurId == userId))
                .ToListAsync();

            // Notifications simples
            dashboard.Notifications = new List<NotificationViewModel>();

            if (dashboard.EtapesEnRetard.Any())
            {
                dashboard.Notifications.Add(new NotificationViewModel
                {
                    Titre = "Étapes en retard",
                    Message = $"Vous avez {dashboard.EtapesEnRetard.Count} étape(s) en retard",
                    Type = TypeNotification.Warning,
                    DateCreation = DateTime.Now
                });
            }

            return dashboard;
        }
    }
}