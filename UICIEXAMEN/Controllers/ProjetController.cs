// Controllers/ProjetController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UICIEXAMEN.Data;
using UICIEXAMEN.Helpers;
using UICIEXAMEN.Models;
using UICIEXAMEN.Models.ViewModels;
using UICIEXAMEN.Services;

namespace UICIEXAMEN.Controllers
{
    public class ProjetController : BaseController
    {
        private readonly IProjetService _projetService;
        private readonly IUserService _userService;
        private readonly IDocumentService _documentService;
        private readonly ILogService _logService;
        private readonly EHousingContext _context;

        public ProjetController(IProjetService projetService, IUserService userService,
    IDocumentService documentService, ILogService logService, EHousingContext context)
        {
            _projetService = projetService;
            _userService = userService;
            _documentService = documentService;
            _logService = logService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                List<Projet> projets;

                if (userRole == UserRole.Admin)
                {
                    projets = await _projetService.GetAllAsync();
                }
                else
                {
                    projets = await _projetService.GetByUserAsync(userId, userRole);
                }

                ViewBag.UserRole = userRole;
                return View(projets);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du chargement des projets.");
                return View(new List<Projet>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> AddEtapeTest(int projetId, string nom, string status, int ordre)
        {
            try
            {
                if (!Enum.TryParse<StatusEtape>(status, out var statusEnum))
                {
                    statusEnum = StatusEtape.EnAttente;
                }

                var etape = new EtapeProjet
                {
                    ProjetId = projetId,
                    Nom = nom,
                    Status = statusEnum,
                    Ordre = ordre,
                    DateDebut = DateTime.Now.AddDays(ordre * 7),
                    DateFinPrevue = DateTime.Now.AddDays(ordre * 7 + 14)
                };

                _context.EtapesProjets.Add(etape);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = $"Étape '{nom}' créée" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> CreateDefaultEtapes(int projetId)
        {
            try
            {
                // Vérifier si des étapes existent déjà
                var existingEtapes = await _context.EtapesProjets
                    .Where(e => e.ProjetId == projetId)
                    .CountAsync();

                if (existingEtapes > 0)
                {
                    return Json(new { success = false, message = "Des étapes existent déjà pour ce projet" });
                }

                var etapesDefaut = new List<EtapeProjet>
        {
            new EtapeProjet { ProjetId = projetId, Nom = "Étude de faisabilité", Ordre = 1, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now, DateFinPrevue = DateTime.Now.AddDays(7) },
            new EtapeProjet { ProjetId = projetId, Nom = "Conception architecturale", Ordre = 2, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(7), DateFinPrevue = DateTime.Now.AddDays(21) },
            new EtapeProjet { ProjetId = projetId, Nom = "Demande de permis", Ordre = 3, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(21), DateFinPrevue = DateTime.Now.AddDays(35) },
            new EtapeProjet { ProjetId = projetId, Nom = "Préparation du terrain", Ordre = 4, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(35), DateFinPrevue = DateTime.Now.AddDays(49) },
            new EtapeProjet { ProjetId = projetId, Nom = "Fondations", Ordre = 5, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(49), DateFinPrevue = DateTime.Now.AddDays(70) },
            new EtapeProjet { ProjetId = projetId, Nom = "Structure (R+1)", Ordre = 6, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(70), DateFinPrevue = DateTime.Now.AddDays(105) },
            new EtapeProjet { ProjetId = projetId, Nom = "Toiture", Ordre = 7, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(105), DateFinPrevue = DateTime.Now.AddDays(120) },
            new EtapeProjet { ProjetId = projetId, Nom = "Finitions", Ordre = 8, Status = StatusEtape.EnAttente, DateDebut = DateTime.Now.AddDays(120), DateFinPrevue = DateTime.Now.AddDays(150) }
        };

                _context.EtapesProjets.AddRange(etapesDefaut);
                await _context.SaveChangesAsync();

                // Log de l'action
                await _logService.LogActionAsync(projetId, GetCurrentUserId(), TypeAction.Creation,
                    $"Création des étapes par défaut ({etapesDefaut.Count} étapes)");

                return Json(new { success = true, message = $"{etapesDefaut.Count} étapes créées avec succès !" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur CreateDefaultEtapes: {ex.Message}");
                return Json(new { success = false, message = "Erreur lors de la création des étapes" });
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var projet = await _projetService.GetByIdWithDetailsAsync(id);

                if (projet == null)
                {
                    ShowErrorMessage("Projet introuvable.");
                    return RedirectToAction("Index");
                }

                // Vérifier les autorisations
                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                if (userRole != UserRole.Admin &&
                    projet.ClientId != userId &&
                    projet.IngenieurId != userId)
                {
                    ShowErrorMessage("Vous n'avez pas l'autorisation de voir ce projet.");
                    return RedirectToAction("Index");
                }

                ViewBag.CanEdit = userRole == UserRole.Admin ||
                                 (userRole == UserRole.Ingenieur && projet.IngenieurId == userId);

                ViewBag.UserRole = userRole;

                // Debug: Vérifier le nombre d'étapes
                Console.WriteLine($"Projet {projet.Id} - Nombre d'étapes: {projet.Etapes?.Count ?? 0}");

                return View(projet);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur Details: {ex.Message}");
                ShowErrorMessage("Erreur lors du chargement des détails du projet.");
                return RedirectToAction("Index");
            }
        }

        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> Create()
        {
            try
            {
                var viewModel = new ProjetViewModel();
                await LoadSelectLists(viewModel);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du chargement du formulaire.");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> Create(ProjetViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadSelectLists(viewModel);
                    return View(viewModel);
                }

                var projet = new Projet
                {
                    Nom = viewModel.Nom,
                    Description = viewModel.Description,
                    DateDebut = viewModel.DateDebut,
                    DateFinPrevue = viewModel.DateFinPrevue,
                    Budget = viewModel.Budget,
                    Status = viewModel.Status,
                    ClientId = viewModel.ClientId,
                    IngenieurId = viewModel.IngenieurId,
                    Adresse = viewModel.Adresse
                };

                var userId = GetCurrentUserId();

                if (await _projetService.CreateAsync(projet, userId))
                {
                    ShowSuccessMessage($"Projet '{projet.Nom}' créé avec succès !");
                    return RedirectToAction("Details", new { id = projet.Id });
                }
                else
                {
                    ModelState.AddModelError("", "Erreur lors de la création du projet.");
                    ShowErrorMessage("Impossible de créer le projet.");
                }

                await LoadSelectLists(viewModel);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors de la création du projet.");
                await LoadSelectLists(viewModel);
                return View(viewModel);
            }
        }

        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var projet = await _projetService.GetByIdAsync(id);

                if (projet == null)
                {
                    ShowErrorMessage("Projet introuvable.");
                    return RedirectToAction("Index");
                }

                // Vérifier les autorisations
                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                if (userRole != UserRole.Admin &&
                    (userRole != UserRole.Ingenieur || projet.IngenieurId != userId))
                {
                    ShowErrorMessage("Vous n'avez pas l'autorisation de modifier ce projet.");
                    return RedirectToAction("Details", new { id });
                }

                var viewModel = new ProjetViewModel
                {
                    Id = projet.Id,
                    Nom = projet.Nom,
                    Description = projet.Description,
                    DateDebut = projet.DateDebut,
                    DateFinPrevue = projet.DateFinPrevue,
                    Budget = projet.Budget,
                    Status = projet.Status,
                    ClientId = projet.ClientId,
                    IngenieurId = projet.IngenieurId,
                    Adresse = projet.Adresse
                };

                await LoadSelectLists(viewModel);

                // Ajouter des infos de debug
                ViewBag.DebugInfo = new
                {
                    ProjetId = projet.Id,
                    UserId = userId,
                    UserRole = userRole.ToString(),
                    CanEdit = true
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur dans Edit GET: {ex.Message}");
                ShowErrorMessage($"Erreur lors du chargement: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> Edit(int id, ProjetViewModel viewModel)
        {
            try
            {
                if (id != viewModel.Id)
                {
                    ShowErrorMessage("Identifiant de projet invalide.");
                    return RedirectToAction("Index");
                }

                if (!ModelState.IsValid)
                {
                    await LoadSelectLists(viewModel);
                    return View(viewModel);
                }

                // Vérifier que le projet existe
                var existingProjet = await _projetService.GetByIdAsync(id);
                if (existingProjet == null)
                {
                    ShowErrorMessage("Projet introuvable.");
                    return RedirectToAction("Index");
                }

                // Vérifier les autorisations
                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                if (userRole != UserRole.Admin &&
                    (userRole != UserRole.Ingenieur || existingProjet.IngenieurId != userId))
                {
                    ShowErrorMessage("Vous n'avez pas l'autorisation de modifier ce projet.");
                    return RedirectToAction("Details", new { id });
                }

                // Créer l'objet projet avec toutes les propriétés
                var projet = new Projet
                {
                    Id = viewModel.Id,
                    Nom = viewModel.Nom?.Trim(),
                    Description = viewModel.Description?.Trim(),
                    DateDebut = viewModel.DateDebut,
                    DateFinPrevue = viewModel.DateFinPrevue,
                    Budget = viewModel.Budget,
                    Status = viewModel.Status,
                    ClientId = viewModel.ClientId,
                    IngenieurId = viewModel.IngenieurId,
                    Adresse = viewModel.Adresse?.Trim(),
                    // Conserver les dates existantes
                    DateCreation = existingProjet.DateCreation
                };

                var success = await _projetService.UpdateAsync(projet, userId);

                if (success)
                {
                    ShowSuccessMessage($"Projet '{projet.Nom}' modifié avec succès !");
                    return RedirectToAction("Details", new { id = projet.Id });
                }
                else
                {
                    ModelState.AddModelError("", "Erreur lors de la modification du projet. Vérifiez les données saisies.");
                    ShowErrorMessage("Impossible de modifier le projet. Vérifiez les données.");
                }

                await LoadSelectLists(viewModel);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Log détaillé de l'erreur
                Console.WriteLine($"Erreur dans Edit POST: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                ShowErrorMessage($"Erreur technique lors de la modification: {ex.Message}");
                await LoadSelectLists(viewModel);
                return View(viewModel);
            }
        }

        [HttpGet]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> TestEdit(int id)
        {
            try
            {
                var projet = await _projetService.GetByIdAsync(id);
                if (projet == null)
                {
                    return Json(new { error = "Projet introuvable" });
                }

                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                return Json(new
                {
                    projetId = projet.Id,
                    projetNom = projet.Nom,
                    userId = userId,
                    userRole = userRole.ToString(),
                    canEdit = userRole == UserRole.Admin ||
                             (userRole == UserRole.Ingenieur && projet.IngenieurId == userId),
                    clientId = projet.ClientId,
                    ingenieurId = projet.IngenieurId
                });
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole(UserRole.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userId = GetCurrentUserId();

                if (await _projetService.DeleteAsync(id, userId))
                {
                    ShowSuccessMessage("Projet supprimé avec succès !");
                }
                else
                {
                    ShowErrorMessage("Erreur lors de la suppression du projet.");
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors de la suppression du projet.");
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> Calendar(int id)
        {
            try
            {
                var etapes = await _projetService.GetEtapesAsync(id);

                var calendarEvents = etapes.Select(e => new
                {
                    id = e.Id,
                    title = e.Nom,
                    start = e.DateDebut.ToString("yyyy-MM-dd"),
                    end = e.DateFinPrevue?.ToString("yyyy-MM-dd") ?? e.DateDebut.AddDays(1).ToString("yyyy-MM-dd"),
                    backgroundColor = e.Status switch
                    {
                        StatusEtape.EnAttente => "#ffc107",
                        StatusEtape.EnCours => "#0d6efd",
                        StatusEtape.Termine => "#198754",
                        _ => "#6c757d"
                    },
                    borderColor = e.Status switch
                    {
                        StatusEtape.EnAttente => "#ffca2c",
                        StatusEtape.EnCours => "#0b5ed7",
                        StatusEtape.Termine => "#157347",
                        _ => "#5c636a"
                    },
                    description = e.Description,
                    status = e.Status.ToString()
                }).ToList();

                ViewBag.CalendarEvents = System.Text.Json.JsonSerializer.Serialize(calendarEvents);
                ViewBag.ProjetId = id;

                return View(etapes);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du chargement du calendrier.");
                return RedirectToAction("Details", new { id });
            }
        }

        private async Task LoadSelectLists(ProjetViewModel viewModel)
        {
            try
            {
                viewModel.Clients = await _userService.GetUsersByRoleAsync(UserRole.Client);
                viewModel.Ingenieurs = await _userService.GetUsersByRoleAsync(UserRole.Ingenieur);

                // Vérifier que les listes ne sont pas vides
                if (!viewModel.Clients.Any())
                {
                    Console.WriteLine("Attention: Aucun client trouvé");
                }
                if (!viewModel.Ingenieurs.Any())
                {
                    Console.WriteLine("Attention: Aucun ingénieur trouvé");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur dans LoadSelectLists: {ex.Message}");
                viewModel.Clients = new List<User>();
                viewModel.Ingenieurs = new List<User>();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> UpdateEtapeStatus(int etapeId, string status)
        {
            try
            {
                if (!Enum.TryParse<StatusEtape>(status, out var statusEnum))
                {
                    return Json(new { success = false, message = "Statut invalide." });
                }

                var userId = GetCurrentUserId();
                var success = await _projetService.UpdateEtapeStatusAsync(etapeId, statusEnum, userId);

                if (success)
                {
                    return Json(new { success = true, message = "Statut mis à jour avec succès !" });
                }
                else
                {
                    return Json(new { success = false, message = "Erreur lors de la mise à jour du statut." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur UpdateEtapeStatus: {ex.Message}");
                return Json(new { success = false, message = "Erreur serveur." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur, UserRole.Client)]
        public async Task<IActionResult> AddComment(int projetId, string contenu)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(contenu))
                {
                    return Json(new { success = false, message = "Le commentaire ne peut pas être vide." });
                }

                var commentaire = new CommentaireProjet
                {
                    ProjetId = projetId,
                    AuteurId = GetCurrentUserId(),
                    Contenu = contenu.Trim(),
                    DateCreation = DateTime.Now
                };

                _context.CommentairesProjets.Add(commentaire);
                await _context.SaveChangesAsync();

                // Log de l'action
                await _logService.LogActionAsync(projetId, GetCurrentUserId(), TypeAction.AjoutCommentaire,
                    $"Ajout d'un commentaire");

                var user = await _userService.GetByIdAsync(GetCurrentUserId());

                return Json(new
                {
                    success = true,
                    message = "Commentaire ajouté avec succès !",
                    comment = new
                    {
                        auteur = $"{user?.Prenom} {user?.Nom}",
                        contenu = contenu,
                        date = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur AddComment: {ex.Message}");
                return Json(new { success = false, message = "Erreur lors de l'ajout du commentaire." });
            }
        }

        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> AddEtape(int projetId)
        {
            var projet = await _projetService.GetByIdAsync(projetId);
            if (projet == null)
            {
                ShowErrorMessage("Projet introuvable.");
                return RedirectToAction("Index");
            }

            var viewModel = new EtapeProjetViewModel
            {
                ProjetId = projetId,
                DateDebut = DateTime.Now.Date
            };

            ViewBag.ProjetNom = projet.Nom;
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> AddEtape(EtapeProjetViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var projet = await _projetService.GetByIdAsync(viewModel.ProjetId);
                    ViewBag.ProjetNom = projet?.Nom;
                    return View(viewModel);
                }

                var etape = new EtapeProjet
                {
                    Nom = viewModel.Nom,
                    Description = viewModel.Description,
                    DateDebut = viewModel.DateDebut,
                    DateFinPrevue = viewModel.DateFinPrevue,
                    Status = viewModel.Status,
                    ProjetId = viewModel.ProjetId,
                    CoutPrevu = viewModel.CoutPrevu,
                    CoutReel = viewModel.CoutReel
                };

                var userId = GetCurrentUserId();
                var success = await _projetService.AddEtapeAsync(etape, userId);

                if (success)
                {
                    ShowSuccessMessage($"Étape '{etape.Nom}' ajoutée avec succès !");
                    return RedirectToAction("Details", new { id = viewModel.ProjetId });
                }
                else
                {
                    ModelState.AddModelError("", "Erreur lors de l'ajout de l'étape.");
                }

                var projetForView = await _projetService.GetByIdAsync(viewModel.ProjetId);
                ViewBag.ProjetNom = projetForView?.Nom;
                return View(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur AddEtape POST: {ex.Message}");
                ShowErrorMessage("Erreur lors de l'ajout de l'étape.");
                return View(viewModel);
            }
        }
    }
}