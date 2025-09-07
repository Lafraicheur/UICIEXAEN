// Controllers/DocumentController.cs
using Microsoft.AspNetCore.Mvc;
using UICIEXAMEN.Helpers;
using UICIEXAMEN.Models;
using UICIEXAMEN.Services;

namespace UICIEXAMEN.Controllers
{
    public class DocumentController : BaseController
    {
        private readonly IDocumentService _documentService;
        private readonly IProjetService _projetService;

        public DocumentController(IDocumentService documentService, IProjetService projetService)
        {
            _documentService = documentService;
            _projetService = projetService;
        }

        public async Task<IActionResult> Index(int projetId)
        {
            try
            {
                // Vérifier l'accès au projet
                var projet = await _projetService.GetByIdAsync(projetId);
                if (projet == null)
                {
                    ShowErrorMessage("Projet introuvable.");
                    return RedirectToAction("Index", "Projet");
                }

                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                if (userRole != UserRole.Admin &&
                    projet.ClientId != userId &&
                    projet.IngenieurId != userId)
                {
                    ShowErrorMessage("Vous n'avez pas l'autorisation de voir les documents de ce projet.");
                    return RedirectToAction("Details", "Projet", new { id = projetId });
                }

                var documents = await _documentService.GetByProjetAsync(projetId);

                ViewBag.ProjetId = projetId;
                ViewBag.ProjetNom = projet.Nom;
                ViewBag.MaxFileSize = _documentService.GetMaxFileSize();
                ViewBag.MaxFileSizeFormatted = FileHelper.FormatFileSize(_documentService.GetMaxFileSize());
                ViewBag.CanUpload = userRole == UserRole.Admin || userRole == UserRole.Ingenieur;

                return View(documents);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du chargement des documents.");
                return RedirectToAction("Index", "Projet");
            }
        }

        [HttpGet]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> Upload(int projetId)
        {
            try
            {
                var projet = await _projetService.GetByIdAsync(projetId);
                if (projet == null)
                {
                    ShowErrorMessage("Projet introuvable.");
                    return RedirectToAction("Index", "Projet");
                }

                ViewBag.ProjetId = projetId;
                ViewBag.ProjetNom = projet.Nom;
                ViewBag.MaxFileSize = _documentService.GetMaxFileSize();
                ViewBag.MaxFileSizeFormatted = FileHelper.FormatFileSize(_documentService.GetMaxFileSize());

                return View();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du chargement de la page d'upload.");
                return RedirectToAction("Index", new { projetId });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> Upload(int projetId, IFormFile file, TypeDocument type, string? description)
        {
            try
            {
                Console.WriteLine($"Début upload - ProjetId: {projetId}, Type: {type}");

                if (file == null || file.Length == 0)
                {
                    Console.WriteLine("Erreur: Aucun fichier sélectionné");
                    if (Request.Headers.Accept.Contains("application/json"))
                    {
                        return Json(new { success = false, message = "Veuillez sélectionner un fichier." });
                    }
                    ShowErrorMessage("Veuillez sélectionner un fichier.");
                    return RedirectToAction("Upload", new { projetId });
                }

                Console.WriteLine($"Fichier reçu: {file.FileName}, Taille: {file.Length} bytes");

                // Vérifier le projet existe
                var projet = await _projetService.GetByIdAsync(projetId);
                if (projet == null)
                {
                    Console.WriteLine($"Erreur: Projet {projetId} non trouvé");
                    if (Request.Headers.Accept.Contains("application/json"))
                    {
                        return Json(new { success = false, message = "Projet introuvable." });
                    }
                    ShowErrorMessage("Projet introuvable.");
                    return RedirectToAction("Index", "Projet");
                }

                // Vérifications de sécurité
                if (!_documentService.IsValidFileType(file.FileName))
                {
                    Console.WriteLine($"Erreur: Type de fichier non autorisé - {file.FileName}");
                    if (Request.Headers.Accept.Contains("application/json"))
                    {
                        return Json(new { success = false, message = "Type de fichier non autorisé." });
                    }
                    ShowErrorMessage("Type de fichier non autorisé.");
                    return RedirectToAction("Upload", new { projetId });
                }

                if (file.Length > _documentService.GetMaxFileSize())
                {
                    Console.WriteLine($"Erreur: Fichier trop volumineux - {file.Length} bytes");
                    var errorMsg = $"Le fichier est trop volumineux. Taille maximale : {FileHelper.FormatFileSize(_documentService.GetMaxFileSize())}";
                    if (Request.Headers.Accept.Contains("application/json"))
                    {
                        return Json(new { success = false, message = errorMsg });
                    }
                    ShowErrorMessage(errorMsg);
                    return RedirectToAction("Upload", new { projetId });
                }

                // Tentative d'upload
                var userId = GetCurrentUserId();
                Console.WriteLine($"Tentative d'upload par utilisateur: {userId}");

                var success = await _documentService.UploadAsync(file, projetId, userId, type, description);

                if (success)
                {
                    Console.WriteLine($"Upload réussi pour le fichier: {file.FileName}");
                    var successMsg = $"Fichier '{file.FileName}' uploadé avec succès !";
                    
                    if (Request.Headers.Accept.Contains("application/json"))
                    {
                        return Json(new { success = true, message = successMsg });
                    }
                    ShowSuccessMessage(successMsg);
                    return RedirectToAction("Index", new { projetId });
                }
                else
                {
                    Console.WriteLine($"Échec de l'upload pour le fichier: {file.FileName}");
                    var errorMsg = "Erreur lors de l'upload du fichier.";
                    
                    if (Request.Headers.Accept.Contains("application/json"))
                    {
                        return Json(new { success = false, message = errorMsg });
                    }
                    ShowErrorMessage(errorMsg);
                    return RedirectToAction("Upload", new { projetId });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception lors de l'upload: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                var errorMsg = $"Erreur inattendue: {ex.Message}";
                
                if (Request.Headers.Accept.Contains("application/json"))
                {
                    return Json(new { success = false, message = errorMsg });
                }
                ShowErrorMessage("Erreur lors de l'upload du fichier.");
                return RedirectToAction("Upload", new { projetId });
            }
        }

        public async Task<IActionResult> Download(int id)
        {
            try
            {
                var document = await _documentService.GetByIdAsync(id);
                if (document == null)
                {
                    ShowErrorMessage("Document introuvable.");
                    return RedirectToAction("Index", "Projet");
                }

                // Vérifier l'accès
                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();
                var projet = document.Projet;

                if (userRole != UserRole.Admin &&
                    projet.ClientId != userId &&
                    projet.IngenieurId != userId)
                {
                    ShowErrorMessage("Vous n'avez pas l'autorisation de télécharger ce document.");
                    return RedirectToAction("Index", new { projetId = projet.Id });
                }

                var result = await _documentService.DownloadAsync(id);
                if (result == null)
                {
                    ShowErrorMessage("Fichier introuvable sur le serveur.");
                    return RedirectToAction("Index", new { projetId = projet.Id });
                }

                return File(result.Value.fileData, result.Value.contentType, result.Value.fileName);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du téléchargement du fichier.");
                return RedirectToAction("Index", "Projet");
            }
        }

        public async Task<IActionResult> Viewer(int id)
        {
            try
            {
                var document = await _documentService.GetByIdAsync(id);
                if (document == null)
                {
                    ShowErrorMessage("Document introuvable.");
                    return RedirectToAction("Index", "Projet");
                }

                // Vérifier l'accès
                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();
                var projet = document.Projet;

                if (userRole != UserRole.Admin &&
                    projet.ClientId != userId &&
                    projet.IngenieurId != userId)
                {
                    ShowErrorMessage("Vous n'avez pas l'autorisation de voir ce document.");
                    return RedirectToAction("Index", new { projetId = projet.Id });
                }

                ViewBag.IsImage = FileHelper.IsImageFile(document.NomFichier);
                ViewBag.IsPdf = document.NomFichier.ToLower().EndsWith(".pdf");

                return View(document);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors de l'affichage du document.");
                return RedirectToAction("Index", "Projet");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole(UserRole.Admin, UserRole.Ingenieur)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var document = await _documentService.GetByIdAsync(id);
                if (document == null)
                {
                    return Json(new { success = false, message = "Document introuvable." });
                }

                var userId = GetCurrentUserId();
                var success = await _documentService.DeleteAsync(id, userId);

                if (success)
                {
                    return Json(new { success = true, message = "Document supprimé avec succès !" });
                }
                else
                {
                    return Json(new { success = false, message = "Erreur lors de la suppression du document." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Erreur serveur." });
            }
        }
    }
}