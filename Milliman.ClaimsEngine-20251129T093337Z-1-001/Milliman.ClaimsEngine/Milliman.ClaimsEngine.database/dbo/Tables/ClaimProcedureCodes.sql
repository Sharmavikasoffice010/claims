CREATE TABLE [dbo].[ClaimProcedureCodes] (
    [Id]            UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [ClaimId]       UNIQUEIDENTIFIER NOT NULL,
    [ProcedureCode] NVARCHAR (20)    NOT NULL,
    CONSTRAINT [PK_ClaimProcedureCodes] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ClaimProcedureCodes_Claims_ClaimId] FOREIGN KEY ([ClaimId]) REFERENCES [dbo].[Claims] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_ClaimProcedureCodes_ClaimId]
    ON [dbo].[ClaimProcedureCodes]([ClaimId] ASC);

