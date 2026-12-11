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
