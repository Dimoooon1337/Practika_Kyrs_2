DECLARE @firstPlayerId uniqueidentifier =
    '11111111-1111-4111-8111-111111111111';
DECLARE @secondPlayerId uniqueidentifier =
    '22222222-2222-4222-8222-222222222222';

SELECT game.GameId, game.Title
FROM dbo.Games AS game
WHERE game.GameId IN
(
    SELECT GameId
    FROM dbo.LibraryEntries
    WHERE PlayerId = @firstPlayerId

    INTERSECT

    SELECT GameId
    FROM dbo.LibraryEntries
    WHERE PlayerId = @secondPlayerId
)
ORDER BY game.Title ASC;
