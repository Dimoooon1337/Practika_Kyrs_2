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
