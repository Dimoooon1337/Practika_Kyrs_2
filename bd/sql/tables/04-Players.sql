CREATE TABLE dbo.Players
(
    PlayerId uniqueidentifier NOT NULL
        CONSTRAINT DF_Players_PlayerId DEFAULT (NEWID()),
    Username nvarchar(40)
        COLLATE Latin1_General_100_CI_AS NOT NULL,
    RegisteredAt datetime2(0) NOT NULL
        CONSTRAINT DF_Players_RegisteredAt
        DEFAULT (SYSUTCDATETIME()),
    IsActive bit NOT NULL
        CONSTRAINT DF_Players_IsActive DEFAULT (1),

    CONSTRAINT PK_Players PRIMARY KEY (PlayerId),
    CONSTRAINT CK_Players_Username
        CHECK (LEN(LTRIM(RTRIM(Username))) >= 3)
);
