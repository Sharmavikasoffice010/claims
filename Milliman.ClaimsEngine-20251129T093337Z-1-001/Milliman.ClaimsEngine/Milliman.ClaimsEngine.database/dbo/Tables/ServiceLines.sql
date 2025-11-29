CREATE TABLE [dbo].[ServiceLines] (
    [Id]            UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [ClaimId]       UNIQUEIDENTIFIER NOT NULL,
    [ServiceCode]   NVARCHAR (20)    NOT NULL,
    [ProcedureCode] NVARCHAR (20)    NOT NULL,
    [ServiceDate]   DATETIME2 (7)    NOT NULL,
    [ChargeAmount]  DECIMAL (18, 2)  NOT NULL,
    [Quantity]      INT              NOT NULL,
    [Modifiers]     NVARCHAR (50)    NOT NULL,
    CONSTRAINT [PK_ServiceLines] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ServiceLines_Claims_ClaimId] FOREIGN KEY ([ClaimId]) REFERENCES [dbo].[Claims] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_ServiceLines_ClaimId]
    ON [dbo].[ServiceLines]([ClaimId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ServiceLines_ServiceDate]
    ON [dbo].[ServiceLines]([ServiceDate] ASC);

