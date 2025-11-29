CREATE TABLE [dbo].[AccidentDetails] (
    [Id]           UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [AccidentDate] DATETIME2 (7)    NULL,
    [AccidentType] NVARCHAR (50)    NOT NULL,
    [Description]  NVARCHAR (500)   NOT NULL,
    CONSTRAINT [PK_AccidentDetails] PRIMARY KEY CLUSTERED ([Id] ASC)
);

