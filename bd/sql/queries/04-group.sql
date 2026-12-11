SELECT
    player.Username,
    COUNT(library.GameId) AS GameCount,
    COALESCE(SUM(library.PurchasePrice), 0) AS TotalSpent,
    COALESCE(SUM(library.PlayTimeHours), 0) AS TotalPlayTime
FROM dbo.Players AS player
LEFT JOIN dbo.LibraryEntries AS library
    ON library.PlayerId = player.PlayerId
GROUP BY player.PlayerId, player.Username
ORDER BY TotalSpent DESC, player.Username ASC;
