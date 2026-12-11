CREATE TABLE dbo.Genres
(
    GenreId int IDENTITY(1, 1) NOT NULL,
    Name nvarchar(50) NOT NULL,

    CONSTRAINT PK_Genres PRIMARY KEY (GenreId),
    CONSTRAINT UQ_Genres_Name UNIQUE (Name)
);
