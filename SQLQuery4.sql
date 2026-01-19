IF OBJECT_ID(N'[Subscribtions]') IS NULL
BEGIN
    CREATE TABLE [Subscribtions] (
        [Id] int NOT NULL IDENTITY,
        [Email] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Subscribtions] PRIMARY KEY ([Id])
    );
END