SET IDENTITY_INSERT dbo.Games ON;

INSERT INTO dbo.Games
(
    GameId,
    DeveloperId,
    Title,
    Price,
    ReleasedAt,
    IsAvailable
)
VALUES
    (1, 1, N'Pixel Meadow', 499.00,
        '2023-02-15T10:00:00', 1),
    (2, 2, N'Castle Builder', 1299.00,
        '2024-03-12T12:00:00', 1),
    (3, 3, N'Star Cartographer', 1999.00,
        '2022-11-01T09:00:00', 1),
    (4, 3, N'Railway Valley', 799.00,
        '2024-09-10T15:00:00', 1),
    (5, 1, N'Puzzle Garden', 299.00,
        '2025-05-20T08:00:00', 1),
    (6, 2, N'Prototype Arena', 0.00,
        '2026-06-01T10:00:00', 0);

SET IDENTITY_INSERT dbo.Games OFF;
