:ON ERROR EXIT

:r .\sql\00-create-database.sql

USE [GameLibraryPractice];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

:r .\sql\tables\01-Developers.sql
:r .\sql\tables\02-Genres.sql
:r .\sql\tables\03-Games.sql
:r .\sql\tables\04-Players.sql
:r .\sql\tables\05-GameGenres.sql
:r .\sql\tables\06-LibraryEntries.sql
:r .\sql\indexes\Players.sql
:r .\sql\seed\01-Developers.sql
:r .\sql\seed\02-Genres.sql
:r .\sql\seed\03-Games.sql
:r .\sql\seed\04-Players.sql
:r .\sql\seed\05-GameGenres.sql
:r .\sql\seed\06-LibraryEntries.sql

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
GO
