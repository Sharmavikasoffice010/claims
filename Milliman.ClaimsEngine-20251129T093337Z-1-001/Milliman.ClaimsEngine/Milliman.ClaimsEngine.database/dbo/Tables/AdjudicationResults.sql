CREATE TABLE [dbo].[AdjudicationResults] (
    [Id]             UNIQUEIDENTIFIER NOT NULL,
    [ClaimId]        UNIQUEIDENTIFIER NOT NULL,
    [Decision]       NVARCHAR (MAX)   NOT NULL,
    [PayoutAmount]   DECIMAL (18, 2)  NULL,
    [DetailsJson]    NVARCHAR (MAX)   NULL,
    [RuleSetVersion] NVARCHAR (MAX)   NOT NULL,
    [ProcessedAt]    DATETIME2 (7)    NOT NULL,
    CONSTRAINT [PK_AdjudicationResults] PRIMARY KEY CLUSTERED ([Id] ASC)
);

