CREATE TABLE [dbo].[ClaimDiagnosisCodes] (
    [Id]            UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [ClaimId]       UNIQUEIDENTIFIER NOT NULL,
    [DiagnosisCode] NVARCHAR (20)    NOT NULL,
    [Sequence]      INT              NOT NULL,
    CONSTRAINT [PK_ClaimDiagnosisCodes] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ClaimDiagnosisCodes_Claims_ClaimId] FOREIGN KEY ([ClaimId]) REFERENCES [dbo].[Claims] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_ClaimDiagnosisCodes_ClaimId]
    ON [dbo].[ClaimDiagnosisCodes]([ClaimId] ASC);

