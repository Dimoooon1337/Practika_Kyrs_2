SELECT
    developer.Name AS DeveloperName,
    game.Title
FROM dbo.Developers AS developer
LEFT JOIN dbo.Games AS game
    ON game.DeveloperId = developer.DeveloperId
ORDER BY developer.Name ASC, game.Title ASC;
