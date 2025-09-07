// Services/DocumentService.cs
using Microsoft.EntityFrameworkCore;
using UICIEXAMEN.Data;
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly EHousingContext _context;
        private readonly ILogService _logService;
        private readonly ISecurityService _securityService;
        private readonly IConfiguration _configuration;
        private readonly string _uploadPath;
        private readonly long _maxFileSize;
        private readonly string[] _allowedExtensions;

        public DocumentService(EHousingContext context, ILogService logService,
            ISecurityService securityService, IConfiguration configuration)
        {
            _context = context;
            _logService = logService;
            _securityService = securityService;
            _configuration = configuration;

            _uploadPath = _configuration["FileUpload:UploadPath"] ?? "wwwroot/uploads";
            _maxFileSize = _configuration.GetValue<long>("FileUpload:MaxFileSize", 104857600); // 100MB par défaut
            _allowedExtensions = _configuration.GetSection("FileUpload:AllowedExtensions").Get<string[]>()
                ?? new[] { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx" };

            // Créer le dossier d'upload s'il n'existe pas
            Directory.CreateDirectory(_uploadPath);
            Directory.CreateDirectory(Path.Combine(_uploadPath, "documents"));
            Directory.CreateDirectory(Path.Combine(_uploadPath, "plans"));
            Directory.CreateDirectory(Path.Combine(_uploadPath, "photos"));
        }

        public async Task<List<DocumentProjet>> GetByProjetAsync(int projetId)
        {
            return await _context.DocumentsProjets
                .Include(d => d.UploadPar)
                .Where(d => d.ProjetId == projetId)
                .OrderByDescending(d => d.DateUpload)
                .ToListAsync();
        }

        public async Task<DocumentProjet?> GetByIdAsync(int id)
        {
            return await _context.DocumentsProjets
                .Include(d => d.Projet)
                .Include(d => d.UploadPar)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<bool> UploadAsync(IFormFile file, int projetId, int userId, TypeDocument type, string? description = null)
        {
            try
            {
                Console.WriteLine($"DocumentService.UploadAsync - Début pour {file?.FileName}");

                // Validations
                if (file == null || file.Length == 0)
                {
                    Console.WriteLine("Erreur: Fichier null ou vide");
                    return false;
                }

                if (file.Length > _maxFileSize)
                {
                    Console.WriteLine($"Erreur: Fichier trop volumineux {file.Length} > {_maxFileSize}");
                    return false;
                }

                if (!IsValidFileType(file.FileName))
                {
                    Console.WriteLine($"Erreur: Type de fichier non valide - {file.FileName}");
                    return false;
                }

                if (!_securityService.IsSecureFileName(file.FileName))
                {
                    Console.WriteLine($"Erreur: Nom de fichier non sécurisé - {file.FileName}");
                    return false;
                }

                // Vérifier que le répertoire d'upload existe
                if (!Directory.Exists(_uploadPath))
                {
                    Console.WriteLine($"Création du répertoire d'upload: {_uploadPath}");
                    Directory.CreateDirectory(_uploadPath);
                }

                // Générer un nom de fichier unique
                var extension = Path.GetExtension(file.FileName);
                var nomFichierUnique = $"{Guid.NewGuid()}{extension}";

                // Déterminer le sous-dossier selon le type
                var sousDestinataire = type switch
                {
                    TypeDocument.Plan => "plans",
                    TypeDocument.Photo => "photos",
                    _ => "documents"
                };

                var cheminSousDossier = Path.Combine(_uploadPath, sousDestinataire);
                if (!Directory.Exists(cheminSousDossier))
                {
                    Console.WriteLine($"Création du sous-dossier: {cheminSousDossier}");
                    Directory.CreateDirectory(cheminSousDossier);
                }

                var cheminComplet = Path.Combine(cheminSousDossier, nomFichierUnique);
                Console.WriteLine($"Chemin de sauvegarde: {cheminComplet}");

                // Sauvegarder le fichier
                using (var stream = new FileStream(cheminComplet, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                Console.WriteLine($"Fichier sauvegardé avec succès: {cheminComplet}");

                // Créer l'entrée en base
                var document = new DocumentProjet
                {
                    NomFichier = file.FileName,
                    CheminFichier = cheminComplet,
                    Type = type,
                    ProjetId = projetId,
                    UploadParId = userId,
                    DateUpload = DateTime.Now,
                    TailleFichier = file.Length,
                    TypeMime = file.ContentType,
                    Description = description
                };

                _context.DocumentsProjets.Add(document);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Entrée créée en base avec l'ID: {document.Id}");

                // Log de l'action
                await _logService.LogActionAsync(projetId, userId, TypeAction.AjoutDocument,
                    $"Upload du document '{file.FileName}'");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception dans DocumentService.UploadAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            try
            {
                var document = await GetByIdAsync(id);
                if (document == null)
                {
                    Console.WriteLine($"Document avec ID {id} non trouvé");
                    return false;
                }

                var projetId = document.ProjetId;
                var nomFichier = document.NomFichier;

                // Supprimer d'abord de la base de données
                _context.DocumentsProjets.Remove(document);
                await _context.SaveChangesAsync();

                // Puis supprimer le fichier physique (même si ça échoue, on a supprimé de la DB)
                try
                {
                    if (File.Exists(document.CheminFichier))
                    {
                        File.Delete(document.CheminFichier);
                        Console.WriteLine($"Fichier physique supprimé: {document.CheminFichier}");
                    }
                    else
                    {
                        Console.WriteLine($"Fichier physique non trouvé: {document.CheminFichier}");
                    }
                }
                catch (Exception fileEx)
                {
                    Console.WriteLine($"Erreur lors de la suppression du fichier physique: {fileEx.Message}");
                    // On continue même si la suppression du fichier échoue
                }

                // Log de l'action
                await _logService.LogActionAsync(projetId, userId, TypeAction.Suppression,
                    $"Suppression du document '{nomFichier}'");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la suppression du document {id}: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<(byte[] fileData, string contentType, string fileName)?> DownloadAsync(int id)
        {
            try
            {
                var document = await GetByIdAsync(id);
                if (document == null || !File.Exists(document.CheminFichier))
                    return null;

                var fileData = await File.ReadAllBytesAsync(document.CheminFichier);
                return (fileData, document.TypeMime ?? "application/octet-stream", document.NomFichier);
            }
            catch
            {
                return null;
            }
        }

        public bool IsValidFileType(string fileName)
        {
            return _securityService.IsValidFileType(fileName, _allowedExtensions);
        }

        public long GetMaxFileSize()
        {
            return _maxFileSize;
        }
    }
}