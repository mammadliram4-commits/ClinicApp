-- =============================================
-- ClinicDB - Klinika Həkimləri
-- SSMS-də bu skripti tam işə salın (F5)
-- =============================================

IF DB_ID(N'ClinicDB') IS NULL
    CREATE DATABASE ClinicDB;
GO

USE ClinicDB;
GO

IF OBJECT_ID(N'dbo.Doctors', N'U') IS NOT NULL DROP TABLE dbo.Doctors;
IF OBJECT_ID(N'dbo.Specialties', N'U') IS NOT NULL DROP TABLE dbo.Specialties;
GO

CREATE TABLE dbo.Specialties
(
    SpecialtyId INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.Doctors
(
    DoctorId    INT IDENTITY(1,1) PRIMARY KEY,
    FullName    NVARCHAR(100) NOT NULL,
    Fee         DECIMAL(10,2) NOT NULL CHECK (Fee > 0),
    Experience  INT NOT NULL DEFAULT 0,
    SpecialtyId INT NOT NULL
        FOREIGN KEY REFERENCES dbo.Specialties(SpecialtyId)
);
GO

INSERT INTO dbo.Specialties (Name) VALUES
(N'Kardioloq'),
(N'Nevroloq'),
(N'Pediatr');
GO

INSERT INTO dbo.Doctors (FullName, Fee, Experience, SpecialtyId) VALUES
(N'Əli Həsənov',     60.00, 12, 1),
(N'Leyla Quliyeva',  45.50,  7, 2),
(N'Rəşad Məmmədov',  50.00,  9, 1),
(N'Günay Əliyeva',   35.00,  4, 3),
(N'Murad İsmayılov', 70.00, 15, 2);
GO

-- Yoxlama
SELECT d.DoctorId, d.FullName, d.Fee, d.Experience, s.Name AS Specialty
FROM dbo.Doctors d
JOIN dbo.Specialties s ON s.SpecialtyId = d.SpecialtyId;
GO
