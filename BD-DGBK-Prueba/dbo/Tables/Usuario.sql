CREATE TABLE [dbo].[Usuario] (
    [Id]              INT            IDENTITY (1, 1) NOT NULL,
    [Nombre]          NVARCHAR (100) NOT NULL,
    [FechaNacimiento] DATE           NOT NULL,
    [Sexo]            CHAR (1)       NOT NULL
);
GO

ALTER TABLE [dbo].[Usuario]
    ADD CONSTRAINT [CK_Usuario_Sexo] CHECK ([Sexo]='F' OR [Sexo]='M');
GO

ALTER TABLE [dbo].[Usuario]
    ADD CONSTRAINT [PK_Usuario] PRIMARY KEY CLUSTERED ([Id] ASC);
GO

