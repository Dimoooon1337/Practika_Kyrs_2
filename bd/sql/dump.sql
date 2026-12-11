USE [master];
GO

IF DB_ID(N'GameLibraryPracticeFromDump') IS NOT NULL
BEGIN
    THROW 50004, N'База для импорта уже существует.', 1;
END;

EXEC (N'CREATE DATABASE [GameLibraryPracticeFromDump];');
GO

USE [GameLibraryPracticeFromDump];

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
BEGIN
    THROW 50003, N'Target database must be empty.', 1;
END;

BEGIN TRY
    BEGIN TRANSACTION;

    CREATE TABLE dbo.Developers
    (
        DeveloperId int IDENTITY(1, 1) NOT NULL,
        Name nvarchar(100) NOT NULL,
        Country nvarchar(60) NULL,

        CONSTRAINT PK_Developers PRIMARY KEY (DeveloperId)
    );

    CREATE TABLE dbo.Genres
    (
        GenreId int IDENTITY(1, 1) NOT NULL,
        Name nvarchar(50) NOT NULL,

        CONSTRAINT PK_Genres PRIMARY KEY (GenreId),
        CONSTRAINT UQ_Genres_Name UNIQUE (Name)
    );

    CREATE TABLE dbo.Games
    (
        GameId int IDENTITY(1, 1) NOT NULL,
        DeveloperId int NOT NULL,
        Title nvarchar(120) NOT NULL,
        Price decimal(10, 2) NOT NULL,
        ReleasedAt datetime2(0) NOT NULL,
        IsAvailable bit NOT NULL
            CONSTRAINT DF_Games_IsAvailable DEFAULT (1),

        CONSTRAINT PK_Games PRIMARY KEY (GameId),
        CONSTRAINT FK_Games_Developers
            FOREIGN KEY (DeveloperId)
            REFERENCES dbo.Developers (DeveloperId),
        CONSTRAINT CK_Games_Price CHECK (Price >= 0)
    );

    CREATE TABLE dbo.Players
    (
        PlayerId uniqueidentifier NOT NULL
            CONSTRAINT DF_Players_PlayerId DEFAULT (NEWID()),
        Username nvarchar(40)
            COLLATE Latin1_General_100_CI_AS NOT NULL,
        RegisteredAt datetime2(0) NOT NULL
            CONSTRAINT DF_Players_RegisteredAt
            DEFAULT (SYSUTCDATETIME()),
        IsActive bit NOT NULL
            CONSTRAINT DF_Players_IsActive DEFAULT (1),

        CONSTRAINT PK_Players PRIMARY KEY (PlayerId),
        CONSTRAINT CK_Players_Username
            CHECK (LEN(LTRIM(RTRIM(Username))) >= 3)
    );

    CREATE TABLE dbo.GameGenres
    (
        GameId int NOT NULL,
        GenreId int NOT NULL,

        CONSTRAINT PK_GameGenres PRIMARY KEY (GameId, GenreId),
        CONSTRAINT FK_GameGenres_Games
            FOREIGN KEY (GameId)
            REFERENCES dbo.Games (GameId),
        CONSTRAINT FK_GameGenres_Genres
            FOREIGN KEY (GenreId)
            REFERENCES dbo.Genres (GenreId)
    );

    CREATE TABLE dbo.LibraryEntries
    (
        PlayerId uniqueidentifier NOT NULL,
        GameId int NOT NULL,
        PurchasedAt datetime2(0) NOT NULL
            CONSTRAINT DF_LibraryEntries_PurchasedAt
            DEFAULT (SYSUTCDATETIME()),
        PurchasePrice decimal(10, 2) NOT NULL,
        PlayTimeHours decimal(10, 2) NOT NULL
            CONSTRAINT DF_LibraryEntries_PlayTimeHours
            DEFAULT (0),
        IsCompleted bit NOT NULL
            CONSTRAINT DF_LibraryEntries_IsCompleted DEFAULT (0),

        CONSTRAINT PK_LibraryEntries
            PRIMARY KEY (PlayerId, GameId),
        CONSTRAINT FK_LibraryEntries_Players
            FOREIGN KEY (PlayerId)
            REFERENCES dbo.Players (PlayerId),
        CONSTRAINT FK_LibraryEntries_Games
            FOREIGN KEY (GameId)
            REFERENCES dbo.Games (GameId),
        CONSTRAINT CK_LibraryEntries_PurchasePrice
            CHECK (PurchasePrice >= 0),
        CONSTRAINT CK_LibraryEntries_PlayTimeHours
            CHECK (PlayTimeHours >= 0)
    );

    CREATE UNIQUE NONCLUSTERED INDEX UX_Players_Username
        ON dbo.Players (Username);

    SET IDENTITY_INSERT dbo.Developers ON;

    INSERT INTO dbo.Developers (DeveloperId, Name, Country)
    VALUES
        (1, N'Meadow Studio', N'Россия'),
        (2, N'Prototype Works', N'Казахстан'),
        (3, N'North Star Games', N'Финляндия'),
        (4, N'Quiet Studio', N'Россия');

    SET IDENTITY_INSERT dbo.Developers OFF;

    SET IDENTITY_INSERT dbo.Genres ON;

    INSERT INTO dbo.Genres (GenreId, Name)
    VALUES
        (1, N'Приключение'),
        (2, N'Симулятор'),
        (3, N'Стратегия'),
        (4, N'Головоломка'),
        (5, N'Гонки');

    SET IDENTITY_INSERT dbo.Genres OFF;

    SET IDENTITY_INSERT dbo.Games ON;

    INSERT INTO dbo.Games
    (
        GameId,
        DeveloperId,
        Title,
        Price,
        ReleasedAt,
        IsAvailable
    )
    VALUES
        (1, 1, N'Pixel Meadow', 499.00,
            '2023-02-15T10:00:00', 1),
        (2, 2, N'Castle Builder', 1299.00,
            '2024-03-12T12:00:00', 1),
        (3, 3, N'Star Cartographer', 1999.00,
            '2022-11-01T09:00:00', 1),
        (4, 3, N'Railway Valley', 799.00,
            '2024-09-10T15:00:00', 1),
        (5, 1, N'Puzzle Garden', 299.00,
            '2025-05-20T08:00:00', 1),
        (6, 2, N'Prototype Arena', 0.00,
            '2026-06-01T10:00:00', 0);

    SET IDENTITY_INSERT dbo.Games OFF;

    INSERT INTO dbo.Players
    (
        PlayerId,
        Username,
        RegisteredAt,
        IsActive
    )
    VALUES
        ('11111111-1111-4111-8111-111111111111',
            N'aster', '2024-01-10T12:00:00', 1),
        ('22222222-2222-4222-8222-222222222222',
            N'nova', '2024-02-15T14:00:00', 1),
        ('33333333-3333-4333-8333-333333333333',
            N'pixel', '2024-03-20T16:00:00', 1),
        ('44444444-4444-4444-8444-444444444444',
            N'orbit', '2024-04-01T10:00:00', 0);

    INSERT INTO dbo.GameGenres (GameId, GenreId)
    VALUES
        (1, 1),
        (1, 2),
        (2, 2),
        (2, 3),
        (3, 1),
        (3, 3),
        (4, 2),
        (5, 4);

    INSERT INTO dbo.LibraryEntries
    (
        PlayerId,
        GameId,
        PurchasedAt,
        PurchasePrice,
        PlayTimeHours,
        IsCompleted
    )
    VALUES
        ('11111111-1111-4111-8111-111111111111',
            1, '2024-04-01T10:00:00', 499.00, 12.50, 0),
        ('11111111-1111-4111-8111-111111111111',
            2, '2024-04-02T11:00:00', 1199.00, 3.00, 0),
        ('11111111-1111-4111-8111-111111111111',
            3, '2024-04-03T12:00:00', 1799.00, 25.00, 1),
        ('22222222-2222-4222-8222-222222222222',
            1, '2024-05-01T13:00:00', 399.00, 10.00, 0),
        ('22222222-2222-4222-8222-222222222222',
            4, '2024-10-01T14:00:00', 699.00, 2.50, 0),
        ('33333333-3333-4333-8333-333333333333',
            2, '2024-06-01T15:00:00', 1299.00, 7.75, 1);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
