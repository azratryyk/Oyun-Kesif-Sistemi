USE NeOynasakDB;
GO

IF COL_LENGTH('dbo.Users', 'Bio') IS NULL
BEGIN
    ALTER TABLE dbo.Users
    ADD Bio NVARCHAR(250) NULL;
END
GO

IF COL_LENGTH('dbo.Users', 'ProfileImagePath') IS NULL
BEGIN
    ALTER TABLE dbo.Users
    ADD ProfileImagePath NVARCHAR(500) NULL;
END
GO