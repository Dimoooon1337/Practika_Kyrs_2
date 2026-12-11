SET IDENTITY_INSERT dbo.Genres ON;

INSERT INTO dbo.Genres (GenreId, Name)
VALUES
    (1, N'Приключение'),
    (2, N'Симулятор'),
    (3, N'Стратегия'),
    (4, N'Головоломка'),
    (5, N'Гонки');

SET IDENTITY_INSERT dbo.Genres OFF;
