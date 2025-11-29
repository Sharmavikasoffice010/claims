CREATE TABLE [dbo].[Claims] (
    [Id]                   UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [CustomAttributesJson] NVARCHAR (MAX)   NOT NULL,
    [SubmissionDate]       DATETIME2 (7)    NULL,
    [AccidentId]           UNIQUEIDENTIFIER NULL,
    [BillingProviderId]    UNIQUEIDENTIFIER NULL,
    [ClaimId]              NVARCHAR (50)    DEFAULT (N'') NOT NULL,
    [ClaimType]            NVARCHAR (50)    DEFAULT (N'') NOT NULL,
    [DRGCode]              NVARCHAR (10)    NULL,
    [DateOfAdmission]      DATETIME2 (7)    NULL,
    [DateOfDischarge]      DATETIME2 (7)    NULL,
    [PatientId]            UNIQUEIDENTIFIER DEFAULT ('00000000-0000-0000-0000-000000000000') NOT NULL,
    [PayerId]              UNIQUEIDENTIFIER DEFAULT ('00000000-0000-0000-0000-000000000000') NOT NULL,
    [PriorAuthNumber]      NVARCHAR (50)    DEFAULT (N'') NOT NULL,
    [ProviderId]           UNIQUEIDENTIFIER NULL,
    [ReferringProviderId]  UNIQUEIDENTIFIER NULL,
    [TotalCharge]          DECIMAL (18, 2)  DEFAULT ((0.0)) NOT NULL,
    CONSTRAINT [PK_Claims] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [CK_Claim_ClaimType] CHECK ([ClaimType]='Professional' OR [ClaimType]='Outpatient' OR [ClaimType]='Inpatient'),
    CONSTRAINT [FK_Claims_AccidentDetails_AccidentId] FOREIGN KEY ([AccidentId]) REFERENCES [dbo].[AccidentDetails] ([Id]),
    CONSTRAINT [FK_Claims_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [dbo].[Patients] ([Id]),
    CONSTRAINT [FK_Claims_Payers_PayerId] FOREIGN KEY ([PayerId]) REFERENCES [dbo].[Payers] ([Id]),
    CONSTRAINT [FK_Claims_Providers_BillingProviderId] FOREIGN KEY ([BillingProviderId]) REFERENCES [dbo].[Providers] ([Id]),
    CONSTRAINT [FK_Claims_Providers_ProviderId] FOREIGN KEY ([ProviderId]) REFERENCES [dbo].[Providers] ([Id]),
    CONSTRAINT [FK_Claims_Providers_ReferringProviderId] FOREIGN KEY ([ReferringProviderId]) REFERENCES [dbo].[Providers] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_AccidentId]
    ON [dbo].[Claims]([AccidentId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_BillingProviderId]
    ON [dbo].[Claims]([BillingProviderId] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Claims_ClaimId]
    ON [dbo].[Claims]([ClaimId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_DRGCode]
    ON [dbo].[Claims]([DRGCode] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_PatientId]
    ON [dbo].[Claims]([PatientId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_PayerId]
    ON [dbo].[Claims]([PayerId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_ProviderId]
    ON [dbo].[Claims]([ProviderId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_ReferringProviderId]
    ON [dbo].[Claims]([ReferringProviderId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_SubmissionDate]
    ON [dbo].[Claims]([SubmissionDate] ASC);

