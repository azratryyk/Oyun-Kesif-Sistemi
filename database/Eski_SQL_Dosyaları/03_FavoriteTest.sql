
USE NeOynasakDB;
GO

-- Örnek kullanıcı
INSERT INTO Users (Username, Email, PasswordHash)
VALUES (N'oyuncu01', N'oyuncu01@test.com', N'test_hash_123');
GO

-- Kullanıcının favorisine RDR2 ekle
INSERT INTO Favorites (UserID, GameID)
SELECT u.UserID, g.GameID
FROM Users u
CROSS JOIN Games g
WHERE u.Username = N'oyuncu01'
AND g.GameName = N'Red Dead Redemption 2';
GO

-- Favorileri listele
SELECT
    u.Username,
    g.GameName,
    f.AddedAt
FROM Favorites f
INNER JOIN Users u ON f.UserID = u.UserID
INNER JOIN Games g ON f.GameID = g.GameID;
GO
