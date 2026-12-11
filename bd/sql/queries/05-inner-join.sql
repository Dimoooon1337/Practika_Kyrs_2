SELECT
    player.Username,
    game.Title,
    developer.Name AS DeveloperName,
    library.PurchasedAt,
    library.PurchasePrice,
    library.PlayTimeHours
FROM dbo.LibraryEntries AS library
INNER JOIN dbo.Players AS player
    ON player.PlayerId = library.PlayerId
INNER JOIN dbo.Games AS game
    ON game.GameId = library.GameId
INNER JOIN dbo.Developers AS developer
    ON developer.DeveloperId = game.DeveloperId
ORDER BY player.Username ASC, game.Title ASC;

SELECT
    game.Title,
    genre.Name AS GenreName
FROM dbo.Games AS game
INNER JOIN dbo.GameGenres AS gameGenre
    ON gameGenre.GameId = game.GameId
INNER JOIN dbo.Genres AS genre
    ON genre.GenreId = gameGenre.GenreId
ORDER BY game.Title ASC, genre.Name ASC;
