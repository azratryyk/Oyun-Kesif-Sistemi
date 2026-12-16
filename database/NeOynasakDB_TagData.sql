/*
===============================================================================
NeOynasak - ETIKET VERILERI
Dosya: NeOynasakDB_TagData.sql

Amac:
- 10 oyun etiketini olusturmak (yoksa).
- Oyunlarla etiketler arasindaki GameTags eslesmelerini eklemek.
- Script tekrar calistirilirsa ayni etiket veya eslesmeyi ikinci kez eklememek.

On kosul:
- NeOynasakDB semasi olusturulmus olmali.
- Games, Genres, Tags ve GameTags tablolarinin mevcut olmasi gerekir.
- Oyun katalog verileri (RAWG aktarimi vb.) yuklenmis olmali.

Not:
- Bu dosya tablo olusturmaz; veri ekler.
- Oyun adlari veritabanindaki GameName alaniyla eslestirilir.
===============================================================================
*/

USE NeOynasakDB;
GO

/* 1. ETIKETLER
   Etiket adlari daha once eklenmisse tekrar eklenmez.
*/
INSERT INTO dbo.Tags (TagName)
SELECT v.TagName
FROM (VALUES
    (N'Açık Dünya'),
    (N'Hikâye Odaklı'),
    (N'Tek Oyunculu'),
    (N'Çok Oyunculu'),
    (N'Co-op'),
    (N'Hayatta Kalma'),
    (N'Zorlayıcı'),
    (N'Ücretsiz'),
    (N'Rekabetçi'),
    (N'Sandbox')
) AS v(TagName)
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Tags t
    WHERE t.TagName = v.TagName
);
GO

/* 2. OYUN - ETIKET ESLESMELERI
   Eslesmeler TagID sabitine bagli degildir; TagName uzerinden bulunur.
   Boylece yeni veritabaninda IDENTITY degerleri farkli olsa da calisir.
*/
;WITH TagAssignments AS
(
    SELECT v.GameName, v.TagName
    FROM (VALUES
        -- Acik Dunya
        (N'Red Dead Redemption 2', N'Açık Dünya'),
        (N'Grand Theft Auto V', N'Açık Dünya'),
        (N'The Witcher 3: Wild Hunt', N'Açık Dünya'),
        (N'Cyberpunk 2077', N'Açık Dünya'),
        (N'The Elder Scrolls V: Skyrim', N'Açık Dünya'),
        (N'Assassin''s Creed Odyssey', N'Açık Dünya'),
        (N'Assassin''s Creed Origins', N'Açık Dünya'),
        (N'No Man''s Sky', N'Açık Dünya'),
        (N'Minecraft', N'Açık Dünya'),
        (N'Far Cry 5', N'Açık Dünya'),

        -- Hikaye Odakli
        (N'Red Dead Redemption 2', N'Hikâye Odaklı'),
        (N'The Witcher 3: Wild Hunt', N'Hikâye Odaklı'),
        (N'The Last of Us', N'Hikâye Odaklı'),
        (N'The Last of Us Part II', N'Hikâye Odaklı'),
        (N'God of War', N'Hikâye Odaklı'),
        (N'God of War Ragnarök', N'Hikâye Odaklı'),
        (N'BioShock Infinite', N'Hikâye Odaklı'),
        (N'Life is Strange', N'Hikâye Odaklı'),
        (N'Detroit: Become Human', N'Hikâye Odaklı'),
        (N'Alan Wake', N'Hikâye Odaklı'),

        -- Tek Oyunculu
        (N'Red Dead Redemption 2', N'Tek Oyunculu'),
        (N'The Witcher 3: Wild Hunt', N'Tek Oyunculu'),
        (N'Cyberpunk 2077', N'Tek Oyunculu'),
        (N'God of War', N'Tek Oyunculu'),
        (N'God of War Ragnarök', N'Tek Oyunculu'),
        (N'Hogwarts Legacy', N'Tek Oyunculu'),
        (N'Hollow Knight', N'Tek Oyunculu'),
        (N'Stardew Valley', N'Tek Oyunculu'),
        (N'Baldur''s Gate 3', N'Tek Oyunculu'),
        (N'Resident Evil 4', N'Tek Oyunculu'),

        -- Co-op
        (N'Borderlands 2', N'Co-op'),
        (N'Borderlands: The Pre-Sequel', N'Co-op'),
        (N'Don''t Starve Together', N'Co-op'),
        (N'Left 4 Dead', N'Co-op'),
        (N'Left 4 Dead 2', N'Co-op'),
        (N'PAYDAY 2', N'Co-op'),
        (N'Portal 2', N'Co-op'),
        (N'Terraria', N'Co-op'),
        (N'Minecraft', N'Co-op'),
        (N'ARK: Survival Evolved', N'Co-op'),
        (N'Destiny 2', N'Co-op'),
        (N'Warframe', N'Co-op'),
        (N'Killing Floor', N'Co-op'),
        (N'Monster Hunter: World', N'Co-op'),
        (N'Warhammer: Vermintide 2', N'Co-op'),

        -- Hayatta Kalma
        (N'ARK: Survival Evolved', N'Hayatta Kalma'),
        (N'Don''t Starve Together', N'Hayatta Kalma'),
        (N'Minecraft', N'Hayatta Kalma'),
        (N'Terraria', N'Hayatta Kalma'),
        (N'This War of Mine', N'Hayatta Kalma'),
        (N'Unturned', N'Hayatta Kalma'),
        (N'Fallout 4', N'Hayatta Kalma'),
        (N'Metro Exodus', N'Hayatta Kalma'),
        (N'No Man''s Sky', N'Hayatta Kalma'),
        (N'Death Stranding', N'Hayatta Kalma'),

        -- Zorlayici
        (N'Dark Souls III', N'Zorlayıcı'),
        (N'Bloodborne', N'Zorlayıcı'),
        (N'Sekiro: Shadows Die Twice', N'Zorlayıcı'),
        (N'Elden Ring', N'Zorlayıcı'),
        (N'Cuphead', N'Zorlayıcı'),
        (N'Hollow Knight', N'Zorlayıcı'),
        (N'Super Meat Boy', N'Zorlayıcı'),
        (N'Dead Cells', N'Zorlayıcı'),

        -- Ucretsiz
        (N'Dota 2', N'Ücretsiz'),
        (N'League of Legends', N'Ücretsiz'),
        (N'Valorant', N'Ücretsiz'),
        (N'Apex Legends', N'Ücretsiz'),
        (N'Warframe', N'Ücretsiz'),
        (N'Team Fortress 2', N'Ücretsiz'),
        (N'Counter-Strike: Global Offensive', N'Ücretsiz'),
        (N'Brawlhalla', N'Ücretsiz'),
        (N'Paladins', N'Ücretsiz'),
        (N'Path of Exile', N'Ücretsiz'),
        (N'War Thunder', N'Ücretsiz'),

        -- Rekabetci
        (N'Valorant', N'Rekabetçi'),
        (N'League of Legends', N'Rekabetçi'),
        (N'Dota 2', N'Rekabetçi'),
        (N'Apex Legends', N'Rekabetçi'),
        (N'Counter-Strike: Global Offensive', N'Rekabetçi'),
        (N'Rocket League', N'Rekabetçi'),
        (N'PlayerUnknown’s Battlegrounds', N'Rekabetçi'),
        (N'Team Fortress 2', N'Rekabetçi'),
        (N'Tom Clancy''s Rainbow Six Siege', N'Rekabetçi'),
        (N'Brawlhalla', N'Rekabetçi'),
        (N'For Honor', N'Rekabetçi'),
        (N'Battlefield 1', N'Rekabetçi'),

        -- Sandbox
        (N'Minecraft', N'Sandbox'),
        (N'Garry''s Mod', N'Sandbox'),
        (N'Terraria', N'Sandbox'),
        (N'No Man''s Sky', N'Sandbox'),
        (N'Cities: Skylines', N'Sandbox'),
        (N'The Elder Scrolls V: Skyrim', N'Sandbox'),
        (N'Grand Theft Auto V', N'Sandbox'),
        (N'Grand Theft Auto: San Andreas', N'Sandbox'),
        (N'Just Cause 3', N'Sandbox'),
        (N'Fallout 4', N'Sandbox')
    ) AS v(GameName, TagName)
)
INSERT INTO dbo.GameTags (GameID, TagID)
SELECT g.GameID, t.TagID
FROM TagAssignments a
INNER JOIN dbo.Games g ON g.GameName = a.GameName
INNER JOIN dbo.Tags t ON t.TagName = a.TagName
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.GameTags gt
    WHERE gt.GameID = g.GameID
      AND gt.TagID = t.TagID
);
GO

/* 3. COK OYUNCULU ETIKETI
   Massively Multiplayer turune sahip oyunlara eklenir.
   Bu bolum de tekrar calistirmaya guvenlidir.
*/
INSERT INTO dbo.GameTags (GameID, TagID)
SELECT DISTINCT gg.GameID, t.TagID
FROM dbo.GameGenres gg
INNER JOIN dbo.Genres gen ON gen.GenreID = gg.GenreID
INNER JOIN dbo.Tags t ON t.TagName = N'Çok Oyunculu'
WHERE gen.GenreName = N'Massively Multiplayer'
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.GameTags gt
      WHERE gt.GameID = gg.GameID
        AND gt.TagID = t.TagID
  );
GO

/* 4. ETIKET DAGILIMINI KONTROL ET
*/
SELECT
    t.TagID,
    t.TagName,
    COUNT(gt.GameID) AS OyunSayisi
FROM dbo.Tags t
LEFT JOIN dbo.GameTags gt ON gt.TagID = t.TagID
GROUP BY t.TagID, t.TagName
ORDER BY t.TagID;
GO
