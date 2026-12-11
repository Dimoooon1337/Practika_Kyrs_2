DECLARE @minimumPrice decimal(10, 2) = 500.00;
DECLARE @maximumPrice decimal(10, 2) = 1500.00;

SELECT
    GameId,
    Title,
    Price,
    ReleasedAt
FROM dbo.Games
WHERE (IsAvailable = 1)
    AND (Price BETWEEN @minimumPrice AND @maximumPrice)
ORDER BY Price DESC, Title ASC;
