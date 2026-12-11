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
