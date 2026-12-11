CREATE TABLE dbo.Developers
(
    DeveloperId int IDENTITY(1, 1) NOT NULL,
    Name nvarchar(100) NOT NULL,
    Country nvarchar(60) NULL,

    CONSTRAINT PK_Developers PRIMARY KEY (DeveloperId)
);
