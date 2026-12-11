SET XACT_ABORT ON;

DECLARE @playerId uniqueidentifier =
    '33333333-3333-4333-8333-333333333333';

BEGIN TRY
    BEGIN TRANSACTION;

    DELETE FROM dbo.LibraryEntries
    OUTPUT deleted.PlayerId, deleted.GameId
    WHERE (PlayerId = @playerId) AND (GameId = 2);

    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
