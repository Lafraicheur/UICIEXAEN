-- Script simple de création de la base de données EHousingDB
-- Compatible avec SQL Server Express et Standard

USE master;
GO

-- Vérifier si la base existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'EHousingDB')
BEGIN
    -- Créer la base de données (chemin automatique)
    CREATE DATABASE [EHousingDB];
    PRINT 'Base de données EHousingDB créée avec succès.';
END
ELSE
BEGIN
    PRINT 'Base de données EHousingDB existe déjà.';
END
GO

-- Utiliser la base
USE [EHousingDB];
GO

-- Afficher les informations de la base
SELECT 
    DB_NAME() as 'Current Database',
    @@SERVERNAME as 'Server Name',
    @@VERSION as 'SQL Server Version';
GO

PRINT 'Base de données EHousingDB prête pour l''application UICIEXAMEN.';