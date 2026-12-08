
USE NeOynasakDB;
GO

-- 5. Oyun ve tür ilişkisi
CREATE TABLE GameGenres (
    GameID INT NOT NULL,
    GenreID INT NOT NULL,
    PRIMARY KEY (GameID, GenreID),
    FOREIGN KEY (GameID) REFERENCES Games(GameID),
    FOREIGN KEY (GenreID) REFERENCES Genres(GenreID)
);
GO

-- 6. Oyun ve platform ilişkisi
CREATE TABLE GamePlatforms (
    GameID INT NOT NULL,
    PlatformID INT NOT NULL,
    PRIMARY KEY (GameID, PlatformID),
    FOREIGN KEY (GameID) REFERENCES Games(GameID),
    FOREIGN KEY (PlatformID) REFERENCES Platforms(PlatformID)
);
GO

-- 7. Favoriler
CREATE TABLE Favorites (
    UserID INT NOT NULL,
    GameID INT NOT NULL,
    AddedAt DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (UserID, GameID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (GameID) REFERENCES Games(GameID)
);
GO

-- 8. Yorumlar ve puanlar
CREATE TABLE Reviews (
    ReviewID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    GameID INT NOT NULL,
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 10),
    Comment NVARCHAR(1000),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (GameID) REFERENCES Games(GameID),
    CONSTRAINT UQ_Reviews_User_Game UNIQUE (UserID, GameID)
);
GO

-- 9. Oyun görselleri
CREATE TABLE GameImages (
    ImageID INT IDENTITY(1,1) PRIMARY KEY,
    GameID INT NOT NULL,
    ImageURL NVARCHAR(500) NOT NULL,
    FOREIGN KEY (GameID) REFERENCES Games(GameID)
);
GO

-- 10. Etiketler
CREATE TABLE Tags (
    TagID INT IDENTITY(1,1) PRIMARY KEY,
    TagName NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- 11. Oyun ve etiket ilişkisi
CREATE TABLE GameTags (
    GameID INT NOT NULL,
    TagID INT NOT NULL,
    PRIMARY KEY (GameID, TagID),
    FOREIGN KEY (GameID) REFERENCES Games(GameID),
    FOREIGN KEY (TagID) REFERENCES Tags(TagID)
);
GO

-- 12. Kullanıcının oyun durumu
CREATE TABLE UserGameStatus (
    UserID INT NOT NULL,
    GameID INT NOT NULL,
    Status NVARCHAR(30) NOT NULL,
    UpdatedAt DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (UserID, GameID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (GameID) REFERENCES Games(GameID),
    CHECK (Status IN (N'Oynanacak', N'Oynanıyor', N'Tamamlandı', N'Bırakıldı'))
);
GO
