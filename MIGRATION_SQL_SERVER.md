# MIGRATION VERS SQL SERVER

## 🎯 Objectif
Migrer l'application UICIEXAMEN de **LocalDB** vers **SQL Server** complet pour respecter le cahier des charges.

## 📋 Étapes de migration

### 1. Vérifications préalables

#### 1.1 Vérifier que SQL Server est installé et démarré
```cmd
# Vérifier les services SQL Server
services.msc
→ Rechercher "SQL Server" et vérifier qu'il est "En cours d'exécution"
```

#### 1.2 Tester la connexion avec SSMS
1. Ouvrir **SQL Server Management Studio (SSMS)**
2. Se connecter à votre instance SQL Server
3. Créer une base de test pour vérifier la connexion

### 2. Configuration des chaînes de connexion

#### 2.1 Chaîne de connexion mise à jour
La chaîne dans `appsettings.json` a été modifiée :

**Avant (LocalDB)** :
```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

**Après (SQL Server)** :
```json
"DefaultConnection": "Server=localhost;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

#### 2.2 Alternatives de connexion disponibles

**SQL Server Express** :
```json
"Server=localhost\\SQLEXPRESS;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

**Instance nommée** :
```json
"Server=.\\MSSQLSERVER;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

**Avec authentification SQL** :
```json
"Server=localhost;Database=EHousingDB;User Id=sa;Password=VotreMotDePasse;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

### 3. Tests de connexion

#### 3.1 Contrôleur de test créé
Un `TestController` a été ajouté avec les endpoints suivants :

- **GET /Test/DatabaseConnection** : Test de connexion
- **GET /Test/ConnectionStrings** : Affiche les différentes options
- **GET /Test/CreateDatabase** : Crée la base et applique les migrations

#### 3.2 URL de test
```
https://localhost:7198/Test/DatabaseConnection
https://localhost:7198/Test/ConnectionStrings
https://localhost:7198/Test/CreateDatabase
```

### 4. Migration des données

#### 4.1 Commandes Entity Framework
```cmd
# Aller dans le répertoire du projet
cd "C:\Users\mac\source\repos\UICIEXAMEN\UICIEXAMEN"

# Supprimer la base existante (LocalDB) si nécessaire
dotnet ef database drop

# Créer une nouvelle migration pour SQL Server
dotnet ef migrations add "MigrationToSqlServer"

# Appliquer les migrations
dotnet ef database update
```

#### 4.2 Commandes alternatives si EF Tools n'est pas installé
```cmd
# Installer EF Tools globalement
dotnet tool install --global dotnet-ef

# Ou l'utiliser via le package
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

### 5. Résolution des problèmes courants

#### 5.1 "Server not found or not accessible"
**Solutions** :
1. Vérifier que SQL Server est démarré
2. Vérifier le nom de l'instance (`localhost`, `localhost\\SQLEXPRESS`, etc.)
3. Activer le protocole TCP/IP dans SQL Server Configuration Manager

#### 5.2 "Login failed"
**Solutions** :
1. Utiliser `Trusted_Connection=true` pour l'authentification Windows
2. Ou configurer un utilisateur SQL avec mot de passe
3. Vérifier que l'utilisateur Windows a les permissions

#### 5.3 "Database does not exist"
**Solutions** :
1. Utiliser l'endpoint `/Test/CreateDatabase`
2. Ou créer manuellement la base dans SSMS
3. Appliquer les migrations avec `dotnet ef database update`

### 6. Configuration de production

#### 6.1 Sécurisation de la chaîne de connexion
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=PROD_SERVER;Database=EHousingDB_PROD;User Id=ehousing_user;Password=SECURE_PASSWORD;MultipleActiveResultSets=true;TrustServerCertificate=true;Encrypt=true"
  }
}
```

#### 6.2 Utilisation des secrets utilisateur (recommandé)
```cmd
# Initialiser les secrets utilisateur
dotnet user-secrets init

# Ajouter la chaîne de connexion sécurisée
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

## ✅ Checklist de validation

- [ ] SQL Server est installé et démarré
- [ ] Connexion testée avec SSMS
- [ ] Chaîne de connexion mise à jour dans `appsettings.json`
- [ ] Test de connexion réussi via `/Test/DatabaseConnection`
- [ ] Base de données créée via `/Test/CreateDatabase`
- [ ] Migrations appliquées avec succès
- [ ] Application démarre sans erreur
- [ ] Login admin fonctionne (`admin@ehousing.com` / `Admin123!`)
- [ ] Création de projet fonctionne
- [ ] Upload de document fonctionne

## 📊 Avantages de SQL Server vs LocalDB

### SQL Server
✅ **Avantages** :
- Performance supérieure
- Gestion avancée (SSMS)
- Backup/restore complets
- Monitoring et statistiques
- Support multi-utilisateurs natif
- Conforme au cahier des charges

### LocalDB
❌ **Limitations** :
- Mono-utilisateur uniquement
- Pas d'outils de gestion avancés
- Performance limitée
- Principalement pour développement

## 🔧 Commandes utiles

### Vérifier la configuration SQL Server
```sql
-- Dans SSMS, exécuter ces requêtes
SELECT @@VERSION;                    -- Version de SQL Server
SELECT @@SERVERNAME;                 -- Nom du serveur
SELECT DB_NAME();                    -- Base de données courante
SELECT SYSTEM_USER;                  -- Utilisateur connecté

-- Lister les bases de données
SELECT name FROM sys.databases;

-- Vérifier l'état du service
SELECT servicename, status_desc FROM sys.dm_server_services;
```

### Debugging des connexions
```csharp
// Dans Program.cs, ajouter plus de logs si nécessaire
builder.Services.AddDbContext<EHousingContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.EnableSensitiveDataLogging(builder.Environment.IsDevelopment());
    options.LogTo(Console.WriteLine, LogLevel.Information);
});
```

## 📝 Notes importantes

1. **Sauvegarde** : Toujours sauvegarder les données avant migration
2. **Tests** : Tester toutes les fonctionnalités après migration
3. **Performance** : SQL Server sera plus performant que LocalDB
4. **Sécurité** : Configurer les permissions utilisateur appropriées
5. **Monitoring** : Activer les logs pour surveiller les performances

---

**✅ Migration réussie = Cahier des charges respecté !**