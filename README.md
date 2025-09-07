# UICIEXAMEN - E-Housing Management System

## 🏠 Description

UICIEXAMEN est une application web de gestion de projets immobiliers développée en **ASP.NET Core 8.0**. Elle permet la gestion complète des projets de construction, depuis la planification jusqu'à la réception, avec un système de rôles et de permissions adapté aux différents acteurs du secteur immobilier.

## ✨ Fonctionnalités principales

### 🔐 Gestion des utilisateurs
- **Authentification sécurisée** avec cookies et BCrypt
- **3 rôles distincts** : Client, Ingénieur, Admin
- **Gestion de profils** et changement de mot de passe
- **Logs de sécurité** pour toutes les tentatives de connexion

### 📋 Gestion des projets
- **CRUD complet** des projets immobiliers
- **Suivi d'étapes** personnalisables (15 étapes par défaut)
- **Gestion budgétaire** avec suivi des coûts prévisionnels et réels
- **Timeline et calendrier** interactifs pour visualiser l'avancement
- **Système de commentaires** pour la communication entre acteurs

### 📁 Gestion documentaire
- **Upload sécurisé** de documents (plans, photos, devis, contrats)
- **Visualisation intégrée** des images et PDFs
- **Téléchargement contrôlé** avec vérifications de permissions
- **Organisation par types** de documents

### 📊 Dashboard et reporting
- **Tableaux de bord personnalisés** selon les rôles
- **Statistiques en temps réel** des projets
- **Notifications** pour les étapes en retard
- **Journal d'activité** complet de toutes les actions

## 🛠 Technologies utilisées

- **Framework** : ASP.NET Core 8.0 MVC
- **Base de données** : SQL Server avec Entity Framework Core
- **Authentification** : Cookie Authentication + BCrypt
- **Frontend** : Bootstrap 5, jQuery, Font Awesome
- **Calendrier** : FullCalendar.js
- **Charts** : Chart.js

## 📋 Prérequis

- **.NET 8.0 SDK** ou supérieur
- **SQL Server** (LocalDB, Express, ou Full)
- **Visual Studio 2022** ou **Visual Studio Code**
- **Node.js** (optionnel, pour les dépendances frontend)

## 🚀 Installation et démarrage

### 1. Cloner le projet
```bash
git clone https://github.com/LaFraicheur/UICIEXAMEN.git
cd UICIEXAMEN
```

### 2. Configurer la base de données
```bash
cd UICIEXAMEN
dotnet ef database update
```

### 3. Restaurer les packages NuGet
```bash
dotnet restore
```

### 4. Lancer l'application
```bash
dotnet run
```

### 5. Accéder à l'application
- **URL** : https://localhost:7198
- **Compte admin par défaut** :
  - Email : `admin@ehousing.com`
  - Mot de passe : `Admin123!`

## 🏗 Architecture du projet

```
UICIEXAMEN/
├── Controllers/           # Contrôleurs MVC
├── Services/             # Services métier
├── Models/               # Modèles de données et ViewModels
├── Data/                 # Contexte EF et migrations
├── Views/                # Vues Razor
├── wwwroot/              # Fichiers statiques
├── Helpers/              # Classes utilitaires
└── Migrations/           # Migrations Entity Framework
```

### Modèle de données
- **User** : Utilisateurs avec rôles
- **Projet** : Projets immobiliers
- **EtapeProjet** : Étapes de construction
- **DocumentProjet** : Documents attachés aux projets
- **CommentaireProjet** : Système de commentaires
- **JournalProjet** : Historique des actions
- **LogAcces** : Logs de sécurité

## 🔒 Sécurité

- **Hachage des mots de passe** avec BCrypt
- **Validation et nettoyage** des entrées utilisateur
- **Protection XSS** avec HtmlEncode
- **Contrôle d'accès** basé sur les rôles
- **Upload sécurisé** avec validation des types de fichiers
- **Logs d'audit** complets

## 👥 Rôles et permissions

### 👤 Client
- Visualiser ses projets
- Ajouter des commentaires
- Consulter les documents
- Voir le planning des étapes

### 👷 Ingénieur
- Gérer les projets assignés
- Modifier les étapes et leur statut
- Uploader des documents
- Créer et modifier des projets

### 🔧 Administrateur
- Accès complet à tous les projets
- Gestion des utilisateurs
- Consultation des logs
- Configuration système

## 📈 Fonctionnalités avancées

- **Glisser-déposer** pour l'upload de fichiers
- **Progression en temps réel** des uploads
- **Calendrier interactif** avec codes couleur par statut
- **Notifications push** pour les échéances
- **Export de données** (à venir)
- **API REST** (à venir)

## 🤝 Contribution

1. Forkez le projet
2. Créez une branche feature (`git checkout -b feature/nouvelle-fonctionnalite`)
3. Committez vos changements (`git commit -m 'Ajout nouvelle fonctionnalité'`)
4. Pushez vers la branche (`git push origin feature/nouvelle-fonctionnalite`)
5. Ouvrez une Pull Request

## 📄 Licence

Ce projet est sous licence MIT. Voir le fichier [LICENSE](LICENSE) pour plus de détails.

## 👨‍💻 Auteur

**Votre Nom**
- GitHub: [@LaFraicheur](https://github.com/LaFraicheur)
- Email: votre.email@example.com

## 🐛 Signaler un bug

Si vous trouvez un bug, merci de [créer une issue](https://github.com/LaFraicheur/UICIEXAMEN/issues) avec :
- Une description claire du problème
- Les étapes pour reproduire le bug
- Votre environnement (OS, navigateur, version .NET)

## 📸 Captures d'écran

### Dashboard Admin
![Dashboard](https://via.placeholder.com/800x400?text=Dashboard+Admin)

### Gestion des projets
![Projets](https://via.placeholder.com/800x400?text=Gestion+Projets)

### Calendrier des étapes
![Calendrier](https://via.placeholder.com/800x400?text=Calendrier+Etapes)

---

⭐ **N'hésitez pas à mettre une étoile au projet si il vous a été utile !** ⭐