
USE NeOynasakDB;
GO

-- Oyunları türleriyle eşleştirelim

INSERT INTO GameGenres (GameID, GenreID)
SELECT g.GameID, ge.GenreID
FROM Games g
CROSS JOIN Genres ge
WHERE
    (g.GameName = N'Red Dead Redemption 2'
     AND ge.GenreName IN (N'Aksiyon', N'Macera'))
 OR (g.GameName = N'The Witcher 3'
     AND ge.GenreName IN (N'RPG', N'Macera'))
 OR (g.GameName = N'Grand Theft Auto V'
     AND ge.GenreName IN (N'Aksiyon', N'Macera'))
 OR (g.GameName = N'Resident Evil 4'
     AND ge.GenreName IN (N'Korku', N'Aksiyon'))
 OR (g.GameName = N'Elden Ring'
     AND ge.GenreName IN (N'RPG', N'Aksiyon'));
GO

-- Oyunları platformlarıyla eşleştirelim

INSERT INTO GamePlatforms (GameID, PlatformID)
SELECT g.GameID, p.PlatformID
FROM Games g
CROSS JOIN Platforms p
WHERE
    (g.GameName = N'Red Dead Redemption 2'
     AND p.PlatformName IN (N'PC'))
 OR (g.GameName = N'The Witcher 3'
     AND p.PlatformName IN (N'PC', N'PlayStation 5',
                            N'Xbox Series X/S', N'Nintendo Switch'))
 OR (g.GameName = N'Grand Theft Auto V'
     AND p.PlatformName IN (N'PC', N'PlayStation 5',
                            N'Xbox Series X/S'))
 OR (g.GameName = N'Resident Evil 4'
     AND p.PlatformName IN (N'PC', N'PlayStation 5',
                            N'Xbox Series X/S'))
 OR (g.GameName = N'Elden Ring'
     AND p.PlatformName IN (N'PC', N'PlayStation 5',
                            N'Xbox Series X/S'));
GO
