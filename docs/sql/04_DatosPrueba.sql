USE DigitalBankPrueba;
GO

EXEC dbo.usp_Usuario_CRUD @Accion = 'C', @Nombre = N'Ana María Gómez', @FechaNacimiento = '1995-03-14', @Sexo = 'F';
EXEC dbo.usp_Usuario_CRUD @Accion = 'C', @Nombre = N'Carlos Pérez',    @FechaNacimiento = '1988-11-02', @Sexo = 'M';
EXEC dbo.usp_Usuario_CRUD @Accion = 'R';
GO
