# DÉPLOIEMENT UICIEXAMEN SUR IIS

## 🎯 Guide complet pour déployer l'application sur Internet Information Services (IIS)

---

## 📋 PRÉREQUIS

### 1. Vérifications système
- **Windows Server** ou **Windows 10/11 Pro/Enterprise**
- **IIS installé** avec les fonctionnalités ASP.NET Core
- **ASP.NET Core Runtime 8.0** installé sur le serveur
- **SQL Server** accessible depuis le serveur IIS

---

## 🔧 ÉTAPE 1: INSTALLATION D'IIS ET MODULES

### 1.1 Activer IIS (si pas déjà fait)

#### Via l'interface graphique :
1. `Panneau de configuration` → `Programmes et fonctionnalités`
2. `Activer ou désactiver des fonctionnalités Windows`
3. Cocher **Internet Information Services**
4. Développer **Services World Wide Web** → **Fonctionnalités de développement d'applications**
5. Cocher :
   - ✅ **ASP.NET 4.8**
   - ✅ **Extensibilité CGI**
   - ✅ **Fonctionnalités HTTP communes**

#### Via PowerShell (en tant qu'administrateur) :
```powershell
# Activer IIS avec les fonctionnalités nécessaires
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServerRole, IIS-WebServer, IIS-CommonHttpFeatures, IIS-NetFxExtensibility45, IIS-ASPNET45
```

### 1.2 Installer ASP.NET Core Hosting Bundle

1. **Télécharger** depuis [Microsoft](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Chercher **"ASP.NET Core Runtime 8.0.x - Windows Hosting Bundle"**
3. **Installer** le package téléchargé
4. **Redémarrer IIS** :
```cmd
net stop was /y
net start w3svc
```

---

## 📦 ÉTAPE 2: PUBLICATION DE L'APPLICATION

### 2.1 Publication en ligne de commande

```cmd
# Aller dans le répertoire du projet
cd "C:\Users\mac\source\repos\UICIEXAMEN\UICIEXAMEN"

# Publier l'application pour IIS
dotnet publish -c Release -o "C:\inetpub\wwwroot\UICIEXAMEN"

# Alternative : publier dans un dossier temporaire puis copier
dotnet publish -c Release -o "C:\temp\UICIEXAMEN-publish"
```

### 2.2 Publication via Visual Studio

1. **Clic droit** sur le projet UICIEXAMEN
2. **Publier**
3. **Dossier** → Choisir `C:\inetpub\wwwroot\UICIEXAMEN`
4. **Publier**

---

## 🌐 ÉTAPE 3: CONFIGURATION DANS IIS

### 3.1 Créer le site dans IIS Manager

1. **Ouvrir IIS Manager** (`inetmgr.exe`)
2. **Clic droit** sur **Sites** → **Ajouter un site Web**
3. **Configuration** :
   - **Nom du site** : `UICIEXAMEN`
   - **Chemin physique** : `C:\inetpub\wwwroot\UICIEXAMEN`
   - **Port** : `80` (HTTP) ou `443` (HTTPS)
   - **Nom d'hôte** : `ehousing.local` (optionnel)

### 3.2 Configuration du pool d'applications

1. **Pools d'applications** → Sélectionner **UICIEXAMEN**
2. **Paramètres de base** :
   - **Version .NET CLR** : **Aucun code managé**
   - **Mode de pipeline** : **Intégré**
3. **Paramètres avancés** :
   - **Activer les applications 32 bits** : **False**
   - **Identité** : **ApplicationPoolIdentity**

### 3.3 Permissions sur les dossiers

```cmd
# Donner les permissions au pool d'application
icacls "C:\inetpub\wwwroot\UICIEXAMEN" /grant "IIS AppPool\UICIEXAMEN:(OI)(CI)F" /T

# Permissions sur le dossier uploads
icacls "C:\inetpub\wwwroot\UICIEXAMEN\wwwroot\uploads" /grant "IIS AppPool\UICIEXAMEN:(OI)(CI)F" /T
```

---

## ⚙️ ÉTAPE 4: CONFIGURATION DE L'APPLICATION

### 4.1 Modifier appsettings.json pour la production

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=EHousingDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Warning"
    }
  },
  "AllowedHosts": "*",
  "FileUpload": {
    "MaxFileSize": 104857600,
    "AllowedExtensions": [ ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx", ".xls", ".xlsx" ],
    "UploadPath": "wwwroot/uploads"
  },
  "Security": {
    "RequireHttps": false,
    "CookieTimeout": 480,
    "SessionTimeout": 480,
    "MaxLoginAttempts": 5,
    "LockoutDuration": 15
  },
  "Application": {
    "Name": "UICIEXAMEN",
    "Version": "1.0.0",
    "Environment": "Production"
  }
}
```

### 4.2 Créer web.config (automatiquement généré, mais pour référence)

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" 
                  arguments=".\UICIEXAMEN.dll" 
                  stdoutLogEnabled="false" 
                  stdoutLogFile=".\logs\stdout" 
                  hostingModel="inprocess">
        <environmentVariables>
          <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
        </environmentVariables>
      </aspNetCore>
    </system.webServer>
  </location>
</configuration>
```

---

## 🗄️ ÉTAPE 5: CONFIGURATION DE LA BASE DE DONNÉES

### 5.1 S'assurer que SQL Server est accessible

```cmd
# Tester depuis le serveur IIS
sqlcmd -S localhost\SQLEXPRESS -E -Q "SELECT @@SERVERNAME"
```

### 5.2 Donner les permissions à l'identité du pool d'application

```sql
-- Se connecter à SQL Server en tant qu'administrateur
USE [master];
GO

-- Créer un login pour l'identité du pool d'application
CREATE LOGIN [IIS APPPOOL\UICIEXAMEN] FROM WINDOWS;
GO

-- Donner l'accès à la base EHousingDB
USE [EHousingDB];
GO
CREATE USER [IIS APPPOOL\UICIEXAMEN] FOR LOGIN [IIS APPPOOL\UICIEXAMEN];
GO
ALTER ROLE db_owner ADD MEMBER [IIS APPPOOL\UICIEXAMEN];
GO
```

---

## 🚀 ÉTAPE 6: DÉPLOIEMENT ET TEST

### 6.1 Script PowerShell de déploiement automatique

```powershell
# Déploiement automatique UICIEXAMEN
param(
    [string]$SourcePath = "C:\Users\mac\source\repos\UICIEXAMEN\UICIEXAMEN",
    [string]$TargetPath = "C:\inetpub\wwwroot\UICIEXAMEN"
)

Write-Host "=== DÉPLOIEMENT UICIEXAMEN SUR IIS ===" -ForegroundColor Green

# 1. Arrêter le site
Write-Host "Arrêt du site..." -ForegroundColor Yellow
Import-Module WebAdministration
Stop-WebSite -Name "UICIEXAMEN" -ErrorAction SilentlyContinue

# 2. Publier l'application
Write-Host "Publication de l'application..." -ForegroundColor Yellow
Set-Location $SourcePath
dotnet publish -c Release -o $TargetPath --self-contained false

# 3. Créer les dossiers nécessaires
Write-Host "Création des dossiers..." -ForegroundColor Yellow
New-Item -Path "$TargetPath\wwwroot\uploads\documents" -ItemType Directory -Force
New-Item -Path "$TargetPath\wwwroot\uploads\photos" -ItemType Directory -Force
New-Item -Path "$TargetPath\wwwroot\uploads\plans" -ItemType Directory -Force
New-Item -Path "$TargetPath\logs" -ItemType Directory -Force

# 4. Définir les permissions
Write-Host "Configuration des permissions..." -ForegroundColor Yellow
icacls $TargetPath /grant "IIS AppPool\UICIEXAMEN:(OI)(CI)F" /T

# 5. Redémarrer le site
Write-Host "Redémarrage du site..." -ForegroundColor Yellow
Start-WebSite -Name "UICIEXAMEN"

Write-Host "=== DÉPLOIEMENT TERMINÉ ===" -ForegroundColor Green
Write-Host "URL: http://localhost" -ForegroundColor Cyan
```

### 6.2 Tests après déploiement

1. **Test de base** : `http://localhost` ou `http://ehousing.local`
2. **Test de connexion** : `http://localhost/Test/DatabaseConnection`
3. **Test d'authentification** : Login avec `admin@ehousing.com` / `Admin123!`

---

## 🔧 ÉTAPE 7: RÉSOLUTION DES PROBLÈMES COURANTS

### 7.1 Erreur "HTTP 500.30 - ASP.NET Core app failed to start"

**Solutions** :
```cmd
# Activer les logs détaillés
# Dans web.config, changer :
stdoutLogEnabled="true"
stdoutLogFile=".\logs\stdout"

# Puis consulter les logs dans C:\inetpub\wwwroot\UICIEXAMEN\logs\
```

### 7.2 Erreur de base de données

**Vérifications** :
1. **Service SQL Server** démarré
2. **Permissions** du pool d'application sur la base
3. **Chaîne de connexion** correcte dans appsettings.json

### 7.3 Erreur de permissions sur les fichiers

```cmd
# Réinitialiser les permissions
icacls "C:\inetpub\wwwroot\UICIEXAMEN" /reset /T
icacls "C:\inetpub\wwwroot\UICIEXAMEN" /grant "IIS AppPool\UICIEXAMEN:(OI)(CI)F" /T
```

### 7.4 Modules manquants

**Installer le Hosting Bundle** :
1. Télécharger depuis [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Installer **ASP.NET Core Runtime 8.0.x - Windows Hosting Bundle**
3. Redémarrer IIS

---

## 📊 ÉTAPE 8: MONITORING ET MAINTENANCE

### 8.1 Logs d'application
- **Logs ASP.NET Core** : `C:\inetpub\wwwroot\UICIEXAMEN\logs\`
- **Logs IIS** : `C:\inetpub\logs\LogFiles\W3SVC1\`
- **Logs Windows** : Event Viewer → Windows Logs → Application

### 8.2 Performance et monitoring
```cmd
# Surveiller l'utilisation mémoire du pool d'application
Get-Counter "\Process(w3wp*)\Working Set"

# Redémarrer le pool d'application si nécessaire
Restart-WebAppPool -Name "UICIEXAMEN"
```

---

## ✅ CHECKLIST DE DÉPLOIEMENT

- [ ] IIS installé avec les fonctionnalités ASP.NET Core
- [ ] ASP.NET Core Hosting Bundle 8.0 installé
- [ ] Application publiée dans `C:\inetpub\wwwroot\UICIEXAMEN`
- [ ] Site web créé dans IIS Manager
- [ ] Pool d'application configuré (No Managed Code)
- [ ] Permissions définies sur les dossiers
- [ ] SQL Server accessible et permissions configurées
- [ ] Base de données EHousingDB créée et peuplée
- [ ] appsettings.json configuré pour la production
- [ ] Test de connexion réussi
- [ ] Login administrateur fonctionnel
- [ ] Upload de fichiers testé
- [ ] Logs activés pour le debugging

---

## 🎯 COMMANDES RAPIDES DE DÉPLOIEMENT

```cmd
# 1. Publier
cd "C:\Users\mac\source\repos\UICIEXAMEN\UICIEXAMEN"
dotnet publish -c Release -o "C:\inetpub\wwwroot\UICIEXAMEN"

# 2. Permissions
icacls "C:\inetpub\wwwroot\UICIEXAMEN" /grant "IIS AppPool\UICIEXAMEN:(OI)(CI)F" /T

# 3. Créer dossiers uploads
mkdir "C:\inetpub\wwwroot\UICIEXAMEN\wwwroot\uploads\documents"
mkdir "C:\inetpub\wwwroot\UICIEXAMEN\wwwroot\uploads\photos"
mkdir "C:\inetpub\wwwroot\UICIEXAMEN\wwwroot\uploads\plans"

# 4. Redémarrer IIS
iisreset
```

---

**Votre application UICIEXAMEN sera accessible à : http://localhost** 🚀