CREATE TABLE [dbo].[Payers] (
    [Id]              UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [PayerIdExternal] NVARCHAR (50)    NOT NULL,
    [Name]            NVARCHAR (200)   NOT NULL,
    CONSTRAINT [PK_Payers] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Payers_PayerIdExternal]
    ON [dbo].[Payers]([PayerIdExternal] ASC);

