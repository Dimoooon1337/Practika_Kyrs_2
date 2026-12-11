SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE dbo.Games
    SET Price = Price + 100.00
    OUTPUT
        inserted.Title,
        deleted.Price AS PreviousPrice,
        inserted.Price AS CurrentPrice
    WHERE GameId = 2;

    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
