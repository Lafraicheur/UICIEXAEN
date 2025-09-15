using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UICIEXAMEN.Data;

namespace UICIEXAMEN.Controllers
{
    public class TestController : Controller
    {
        private readonly EHousingContext _context;
        private readonly IConfiguration _configuration;

        public TestController(EHousingContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<IActionResult> DatabaseConnection()
        {
            try
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                
                // Test de connexion
                var canConnect = await _context.Database.CanConnectAsync();
                
                // Informations sur la base
                var databaseName = _context.Database.GetDbConnection().Database;
                var serverVersion = "Non disponible";
                
                try
                {
                    await _context.Database.OpenConnectionAsync();
                    serverVersion = _context.Database.GetDbConnection().ServerVersion;
                    await _context.Database.CloseConnectionAsync();
                }
                catch (Exception ex)
                {
                    serverVersion = $"Erreur: {ex.Message}";
                }

                // Vérifier les tables existantes
                var tablesExist = false;
                try
                {
                    var userCount = await _context.Users.CountAsync();
                    tablesExist = true;
                }
                catch
                {
                    tablesExist = false;
                }

                var result = new
                {
                    ConnectionString = connectionString,
                    CanConnect = canConnect,
                    DatabaseName = databaseName,
                    ServerVersion = serverVersion,
                    TablesExist = tablesExist,
                    Timestamp = DateTime.Now
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Error = ex.Message,
                    StackTrace = ex.StackTrace,
                    ConnectionString = _configuration.GetConnectionString("DefaultConnection"),
                    Timestamp = DateTime.Now
                });
            }
        }

        public async Task<IActionResult> TestAllConnections()
        {
            var connectionTests = new List<object>();
            
            var testConnections = new Dictionary<string, string>
            {
                {"localhost", "Server=localhost;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"},
                {"localhost\\SQLEXPRESS", "Server=localhost\\SQLEXPRESS;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"},
                {"(local)", "Server=(local);Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"},
                {"(local)\\SQLEXPRESS", "Server=(local)\\SQLEXPRESS;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"},
                {".\\SQLEXPRESS", "Server=.\\SQLEXPRESS;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"},
                {"127.0.0.1", "Server=127.0.0.1;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"},
                {"localhost,1433", "Server=localhost,1433;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"},
                {".\\MSSQLSERVER", "Server=.\\MSSQLSERVER;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"}
            };

            foreach (var test in testConnections)
            {
                try
                {
                    var optionsBuilder = new DbContextOptionsBuilder<EHousingContext>();
                    optionsBuilder.UseSqlServer(test.Value);
                    
                    using (var testContext = new EHousingContext(optionsBuilder.Options))
                    {
                        var canConnect = await testContext.Database.CanConnectAsync();
                        var serverInfo = "Non disponible";
                        
                        if (canConnect)
                        {
                            try
                            {
                                await testContext.Database.OpenConnectionAsync();
                                serverInfo = testContext.Database.GetDbConnection().ServerVersion;
                                await testContext.Database.CloseConnectionAsync();
                            }
                            catch { }
                        }

                        connectionTests.Add(new
                        {
                            Name = test.Key,
                            ConnectionString = test.Value,
                            CanConnect = canConnect,
                            ServerInfo = serverInfo,
                            Status = canConnect ? "✅ SUCCÈS" : "❌ ÉCHEC"
                        });
                    }
                }
                catch (Exception ex)
                {
                    connectionTests.Add(new
                    {
                        Name = test.Key,
                        ConnectionString = test.Value,
                        CanConnect = false,
                        ServerInfo = $"Erreur: {ex.Message}",
                        Status = "❌ EXCEPTION"
                    });
                }
            }

            return Json(new
            {
                TestResults = connectionTests,
                Instructions = new[]
                {
                    "1. Vérifiez que SQL Server est démarré (services.msc → SQL Server)",
                    "2. Cherchez un résultat avec Status = '✅ SUCCÈS'",
                    "3. Si aucun ne fonctionne, vérifiez SQL Server Configuration Manager",
                    "4. Activez TCP/IP et Named Pipes",
                    "5. Redémarrez le service SQL Server après les changements"
                },
                Timestamp = DateTime.Now
            });
        }

        public IActionResult ConnectionStrings()
        {
            var connections = new
            {
                Current = _configuration.GetConnectionString("DefaultConnection"),
                Alternatives = new
                {
                    SqlServerExpress = "Server=localhost\\SQLEXPRESS;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true",
                    SqlServerNamed = "Server=.\\MSSQLSERVER;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true",
                    SqlServerIP = "Server=127.0.0.1;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true",
                    SqlServerPort = "Server=localhost,1433;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
                },
                Instructions = new[]
                {
                    "1. Vérifiez que SQL Server est démarré (services.msc → SQL Server)",
                    "2. Testez avec SQL Server Management Studio (SSMS) d'abord",
                    "3. Si vous utilisez SQL Server Express, changez pour SqlServerExpress",
                    "4. Si vous avez une instance nommée, utilisez Server=.\\NomInstance",
                    "5. Vérifiez que le protocole TCP/IP est activé (SQL Server Configuration Manager)"
                }
            };

            return Json(connections);
        }

        public async Task<IActionResult> CreateDatabaseOnly()
        {
            try
            {
                Console.WriteLine("=== CRÉATION DE LA BASE DE DONNÉES UNIQUEMENT ===");
                
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                Console.WriteLine($"Chaîne de connexion: {connectionString}");

                // Créer seulement la base de données (sans les tables)
                var created = await _context.Database.EnsureCreatedAsync();
                
                return Json(new
                {
                    Success = true,
                    Message = created ? "Base de données créée avec succès" : "Base de données existe déjà",
                    DatabaseCreated = created,
                    ConnectionString = connectionString,
                    Timestamp = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur création base: {ex.Message}");
                
                return Json(new
                {
                    Success = false,
                    Error = ex.Message,
                    InnerException = ex.InnerException?.Message,
                    Timestamp = DateTime.Now
                });
            }
        }

        public async Task<IActionResult> CreateDatabase()
        {
            try
            {
                Console.WriteLine("=== CRÉATION DE LA BASE DE DONNÉES ===");
                
                // Vérifier si on peut se connecter au serveur
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                Console.WriteLine($"Chaîne de connexion: {connectionString}");

                // Créer la base si elle n'existe pas
                await _context.Database.EnsureCreatedAsync();
                Console.WriteLine("Base de données créée ou vérifiée");

                // Appliquer les migrations
                var pendingMigrations = await _context.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                {
                    Console.WriteLine($"Application de {pendingMigrations.Count()} migrations...");
                    await _context.Database.MigrateAsync();
                }

                // Vérifier la création des tables
                var users = await _context.Users.CountAsync();
                var projets = await _context.Projets.CountAsync();

                Console.WriteLine($"Tables créées - Users: {users}, Projets: {projets}");

                return Json(new
                {
                    Success = true,
                    Message = "Base de données créée avec succès",
                    UsersCount = users,
                    ProjetsCount = projets,
                    PendingMigrations = pendingMigrations.ToList(),
                    Timestamp = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur création base: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");

                return Json(new
                {
                    Success = false,
                    Error = ex.Message,
                    StackTrace = ex.StackTrace,
                    Timestamp = DateTime.Now
                });
            }
        }
    }
}