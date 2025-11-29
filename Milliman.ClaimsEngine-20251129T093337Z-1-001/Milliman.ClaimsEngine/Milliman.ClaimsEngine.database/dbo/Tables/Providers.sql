CREATE TABLE [dbo].[Providers] (
    [Id]                 UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [ProviderIdExternal] NVARCHAR (50)    NOT NULL,
    [Name]               NVARCHAR (200)   NOT NULL,
    [AddressId]          UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_Providers] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Providers_Addresses_AddressId] FOREIGN KEY ([AddressId]) REFERENCES [dbo].[Addresses] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_Providers_AddressId]
    ON [dbo].[Providers]([AddressId] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Providers_ProviderIdExternal]
    ON [dbo].[Providers]([ProviderIdExternal] ASC);

