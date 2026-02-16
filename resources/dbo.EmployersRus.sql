CREATE TABLE [dbo].[Employers] (
    [Id]         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Фамилия]   NVARCHAR (50) NOT NULL,
    [Имя]  NVARCHAR (50) NOT NULL,
    [Отчество] NVARCHAR (50) NULL,
    [Таб.Номер]     NVARCHAR (50) NOT NULL,
    
);

