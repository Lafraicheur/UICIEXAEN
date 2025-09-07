// Program.cs - VERSION SIMPLIFIÉE POUR RÉSOUDRE LE PROBLÈME

using UICIEXAMEN.Data;
using UICIEXAMEN.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configuration de la base de données
builder.Services.AddDbContext<EHousingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configuration de l'authentification - SIMPLIFIÉE
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.Name = "EHousingAuth";
        // Supprimer les options qui peuvent causer des problèmes
    });

// Configuration des sessions - SIMPLIFIÉE
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Services personnalisés - AVEC GESTION D'ERREUR
try
{
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<IProjetService, ProjetService>();
    builder.Services.AddScoped<IDocumentService, DocumentService>();
    builder.Services.AddScoped<ISecurityService, SecurityService>();
    builder.Services.AddScoped<ILogService, LogService>();
}
catch (Exception ex)
{
    Console.WriteLine($"Erreur lors de l'enregistrement des services: {ex.Message}");
}

var app = builder.Build();

// Configuration du pipeline HTTP - ORDRE CORRECT ET SIMPLIFIÉ
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ORDRE CRITIQUE : Session AVANT Authentication
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Configuration des routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Initialisation de la base de données - AVEC GESTION D'ERREUR
try
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<EHousingContext>();

        // S'assurer que la base existe
        context.Database.EnsureCreated();

        // Créer l'utilisateur admin s'il n'existe pas
        if (!context.Users.Any(u => u.Email == "admin@ehousing.com"))
        {
            var adminUser = new UICIEXAMEN.Models.User
            {
                Nom = "Admin",
                Prenom = "Système",
                Email = "admin@ehousing.com",
                MotDePasse = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UICIEXAMEN.Models.UserRole.Admin,
                DateCreation = DateTime.Now,
                EstActif = true,
                Telephone = "0000000000"
            };

            context.Users.Add(adminUser);
            context.SaveChanges();

            Console.WriteLine("Utilisateur admin créé avec succès!");
        }
        else
        {
            Console.WriteLine("Utilisateur admin existe déjà.");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Erreur lors de l'initialisation de la base: {ex.Message}");
    // Ne pas arrêter l'application pour une erreur de base
}

Console.WriteLine("Application E-Housing démarrée!");
Console.WriteLine("URL: https://localhost:7198");
Console.WriteLine("Login: admin@ehousing.com");
Console.WriteLine("Password: Admin123!");

app.Run();