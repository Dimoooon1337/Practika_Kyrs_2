USE [master];

DECLARE @backupPath nvarchar(260) =
    N'C:\SqlBackups\GameLibraryPractice.bak';
DECLARE @backupSet int = 1;
DECLARE @dataFile nvarchar(260) =
    N'C:\SqlData\GameLibraryPracticeRestored.mdf';
DECLARE @logFile nvarchar(260) =
    N'C:\SqlData\GameLibraryPracticeRestored_log.ldf';

IF DB_ID(N'GameLibraryPracticeRestored') IS NOT NULL
BEGIN
    THROW 50002, N'База для восстановления уже существует.', 1;
END;

RESTORE DATABASE [GameLibraryPracticeRestored]
FROM DISK = @backupPath
WITH
    FILE = @backupSet,
    MOVE N'GameLibraryPractice' TO @dataFile,
    MOVE N'GameLibraryPractice_log' TO @logFile,
    RECOVERY,
    CHECKSUM,
    STATS = 10;
