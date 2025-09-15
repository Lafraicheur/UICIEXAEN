-- Script de création de la base de données EHousingDB
-- Pour SQL Server

USE master;
GO

-- Supprimer la base si elle existe déjà (optionnel)
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'EHousingDB')
BEGIN
    ALTER DATABASE [EHousingDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [EHousingDB];
    PRINT 'Base de données EHousingDB supprimée.';
END
GO

-- Créer la nouvelle base de données
CREATE DATABASE [EHousingDB]
ON 
( NAME = N'EHousingDB', 
  FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\EHousingDB.mdf', 
  SIZE = 100MB, 
  MAXSIZE = 1GB, 
  FILEGROWTH = 10MB )
LOG ON 
( NAME = N'EHousingDB_Log', 
  FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\EHousingDB_Log.ldf', 
  SIZE = 10MB, 
  MAXSIZE = 100MB, 
  FILEGROWTH = 5MB );
GO

PRINT 'Base de données EHousingDB créée avec succès.';

-- Utiliser la nouvelle base
USE [EHousingDB];
GO

-- Vérifier la création
SELECT 
    name as 'Database Name',
    database_id,
    create_date,
    state_desc as 'State'
FROM sys.databases 
WHERE name = 'EHousingDB';
GO

PRINT 'Script terminé. Base de données EHousingDB prête pour les migrations Entity Framework.';