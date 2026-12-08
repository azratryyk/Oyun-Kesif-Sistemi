
USE NeOynasakDB;
GO

-- Oyun türleri
INSERT INTO Genres (GenreName)
VALUES
(N'Aksiyon'),
(N'RPG'),
(N'Korku'),
(N'Macera'),
(N'Strateji'),
(N'Spor'),
(N'FPS');
GO

-- Platformlar
INSERT INTO Platforms (PlatformName)
VALUES
(N'PC'),
(N'PlayStation 5'),
(N'Xbox Series X/S'),
(N'Nintendo Switch');
GO

-- Örnek oyunlar
INSERT INTO Games
(GameName, Description, ReleaseDate, Developer, Publisher)
VALUES
(N'Red Dead Redemption 2',
 N'Vahşi batıda geçen açık dünya macera oyunu.',
 '2018-10-26',
 N'Rockstar Games',
 N'Rockstar Games'),

(N'The Witcher 3',
 N'Fantastik dünyada geçen RPG oyunu.',
 '2015-05-19',
 N'CD Projekt Red',
 N'CD Projekt'),

(N'Grand Theft Auto V',
 N'Açık dünya aksiyon oyunu.',
 '2013-09-17',
 N'Rockstar North',
 N'Rockstar Games'),

(N'Resident Evil 4',
 N'Hayatta kalma ve korku oyunu.',
 '2023-03-24',
 N'Capcom',
 N'Capcom'),

(N'Elden Ring',
 N'Açık dünya fantastik aksiyon RPG oyunu.',
 '2022-02-25',
 N'FromSoftware',
 N'Bandai Namco');
GO
