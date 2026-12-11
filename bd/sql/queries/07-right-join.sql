SELECT
    game.Title,
    player.Username
FROM dbo.LibraryEntries AS library
RIGHT JOIN dbo.Games AS game
    ON game.GameId = library.GameId
LEFT JOIN dbo.Players AS player
    ON player.PlayerId = library.PlayerId
ORDER BY game.Title ASC, player.Username ASC;
