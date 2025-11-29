CREATE TABLE [dbo].[Clients] (
    [Id]           UNIQUEIDENTIFIER NOT NULL,
    [ClientId]     NVARCHAR (450)   NOT NULL,
    [DisplayName]  NVARCHAR (MAX)   NOT NULL,
    [ContactEmail] NVARCHAR (MAX)   NOT NULL,
    [Description]  NVARCHAR (MAX)   NOT NULL,
    [AuthProvider] INT              NOT NULL,
    [Active]       BIT              NOT NULL,
    [CreatedAt]    DATETIME2 (7)    NOT NULL,
    [UpdatedAt]    DATETIME2 (7)    NULL,
    [PolicyJson]   NVARCHAR (MAX)   NOT NULL,
    CONSTRAINT [PK_Clients] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Clients_ClientId]
    ON [dbo].[Clients]([ClientId] ASC);

