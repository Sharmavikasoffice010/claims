CREATE TABLE [dbo].[Patients] (
    [Id]                UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [FirstName]         NVARCHAR (100)   NOT NULL,
    [LastName]          NVARCHAR (100)   NOT NULL,
    [DateOfBirth]       DATETIME2 (7)    NULL,
    [MemberId]          NVARCHAR (50)    NOT NULL,
    [Gender]            NVARCHAR (10)    NOT NULL,
    [AddressId]         UNIQUEIDENTIFIER NOT NULL,
    [ComorbidityStatus] NVARCHAR (10)    NOT NULL,
    CONSTRAINT [PK_Patients] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [CK_PatientInfo_Gender] CHECK ([Gender]='O' OR [Gender]='F' OR [Gender]='M' OR [Gender] IS NULL),
    CONSTRAINT [FK_Patients_Addresses_AddressId] FOREIGN KEY ([AddressId]) REFERENCES [dbo].[Addresses] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_Patients_AddressId]
    ON [dbo].[Patients]([AddressId] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Patients_MemberId]
    ON [dbo].[Patients]([MemberId] ASC);

