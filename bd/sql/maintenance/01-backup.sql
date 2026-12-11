USE [master];

DECLARE @backupPath nvarchar(260) =
    N'C:\SqlBackups\GameLibraryPractice.bak';

BACKUP DATABASE [GameLibraryPractice]
TO DISK = @backupPath
WITH
    COPY_ONLY,
    CHECKSUM,
    NOINIT,
    NAME = N'GameLibraryPractice full copy',
    STATS = 10;

RESTORE HEADERONLY
FROM DISK = @backupPath;
