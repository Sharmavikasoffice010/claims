CREATE TABLE [dbo].[Addresses] (
    [Id]      UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [Street]  NVARCHAR (200)   NOT NULL,
    [City]    NVARCHAR (100)   NOT NULL,
    [State]   NVARCHAR (2)     NOT NULL,
    [ZipCode] NVARCHAR (10)    NOT NULL,
    CONSTRAINT [PK_Addresses] PRIMARY KEY CLUSTERED ([Id] ASC)
);

