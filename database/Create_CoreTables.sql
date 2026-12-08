
USE NeOynasakDB;
GO

-- 1. Kullanıcılar
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- 2. Oyun türleri
CREATE TABLE Genres (
    GenreID INT IDENTITY(1,1) PRIMARY KEY,
    GenreName NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- 3. Platformlar
CREATE TABLE Platforms (
    PlatformID INT IDENTITY(1,1) PRIMARY KEY,
    PlatformName NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- 4. Oyunlar
CREATE TABLE Games (
    GameID INT IDENTITY(1,1) PRIMARY KEY,
    GameName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(MAX),
    ReleaseDate DATE,
    Developer NVARCHAR(100),
    Publisher NVARCHAR(100),
    ImageURL NVARCHAR(500)
);
GO
