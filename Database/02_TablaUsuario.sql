USE DigitalBankPrueba;
GO

-- Tabla pedida en la prueba: Nombre (texto 100), Fecha de nacimiento (fecha), Sexo (texto fijo 1).
-- Se agrega Id como llave primaria para poder modificar y eliminar cada registro.
IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuario
    (
        Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuario PRIMARY KEY,
        Nombre          NVARCHAR(100)     NOT NULL,
        FechaNacimiento DATE              NOT NULL,
        Sexo            CHAR(1)           NOT NULL
            CONSTRAINT CK_Usuario_Sexo CHECK (Sexo IN ('M', 'F'))
    );
END
GO
