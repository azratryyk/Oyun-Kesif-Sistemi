
USE NeOynasakDB;
GO

-- Oyunların türlerini listele
SELECT
    Games.GameName,
    Genres.GenreName
FROM Games
INNER JOIN GameGenres
    ON Games.GameID = GameGenres.GameID
INNER JOIN Genres
    ON GameGenres.GenreID = Genres.GenreID;
GO

-- Oyunların platformlarını listele
SELECT
    Games.GameName,
    Platforms.PlatformName
FROM Games
INNER JOIN GamePlatforms
    ON Games.GameID = GamePlatforms.GameID
INNER JOIN Platforms
    ON GamePlatforms.PlatformID = Platforms.PlatformID;
GO
