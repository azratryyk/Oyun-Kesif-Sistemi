
USE NeOynasakDB;
GO

-- Kullanıcı bir oyuna puan ve yorum veriyor
INSERT INTO Reviews (UserID, GameID, Rating, Comment)
SELECT
    u.UserID,
    g.GameID,
    10,
    N'Harika bir açık dünya oyunu!'
FROM Users u
CROSS JOIN Games g
WHERE u.Username = N'oyuncu01'
AND g.GameName = N'Red Dead Redemption 2';
GO

-- Yorumları listele
SELECT
    u.Username,
    g.GameName,
    r.Rating,
    r.Comment,
    r.CreatedAt
FROM Reviews r
INNER JOIN Users u ON r.UserID = u.UserID
INNER JOIN Games g ON r.GameID = g.GameID;
GO
