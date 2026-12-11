USE [master];
GO

IF DB_ID(N'GameLibraryPractice') IS NOT NULL
BEGIN
    THROW 50001, N'База GameLibraryPractice уже существует.', 1;
END;

EXEC (N'CREATE DATABASE [GameLibraryPractice];');
GO
