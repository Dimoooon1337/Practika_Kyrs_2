SET IDENTITY_INSERT dbo.Developers ON;

INSERT INTO dbo.Developers (DeveloperId, Name, Country)
VALUES
    (1, N'Meadow Studio', N'Россия'),
    (2, N'Prototype Works', N'Казахстан'),
    (3, N'North Star Games', N'Финляндия'),
    (4, N'Quiet Studio', N'Россия');

SET IDENTITY_INSERT dbo.Developers OFF;
