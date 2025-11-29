CREATE TABLE [dbo].[ServiceLineDiagnosisPointers] (
    [Id]            UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [ServiceLineId] UNIQUEIDENTIFIER NOT NULL,
    [PointerValue]  INT              NOT NULL,
    CONSTRAINT [PK_ServiceLineDiagnosisPointers] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ServiceLineDiagnosisPointers_ServiceLines_ServiceLineId] FOREIGN KEY ([ServiceLineId]) REFERENCES [dbo].[ServiceLines] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_ServiceLineDiagnosisPointers_ServiceLineId]
    ON [dbo].[ServiceLineDiagnosisPointers]([ServiceLineId] ASC);

