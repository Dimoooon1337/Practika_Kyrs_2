USE [master];

DECLARE @backupPath nvarchar(260) =
    N'C:\SqlBackups\GameLibraryPractice.bak';

DECLARE @backupSet int = 1;

RESTORE HEADERONLY
FROM DISK = @backupPath;

RESTORE FILELISTONLY
FROM DISK = @backupPath
WITH FILE = @backupSet;

RESTORE VERIFYONLY
FROM DISK = @backupPath
WITH FILE = @backupSet, CHECKSUM;
