USE DigitalBankPrueba;
GO

/*
    Procedimiento único para el CRUD de dbo.Usuario.
    @Accion:
        'C' = Crear      -> devuelve el Id nuevo
        'R' = Consultar  -> todos los usuarios, o uno si se envía @Id
        'U' = Modificar  -> devuelve filas afectadas
        'D' = Eliminar   -> devuelve filas afectadas
*/
CREATE OR ALTER PROCEDURE dbo.usp_Usuario_CRUD
    @Accion          CHAR(1),
    @Id              INT           = NULL,
    @Nombre          NVARCHAR(100) = NULL,
    @FechaNacimiento DATE          = NULL,
    @Sexo            CHAR(1)       = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Accion = 'C'
    BEGIN
        INSERT INTO dbo.Usuario (Nombre, FechaNacimiento, Sexo)
        VALUES (@Nombre, @FechaNacimiento, @Sexo);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
        RETURN;
    END

    IF @Accion = 'R'
    BEGIN
        SELECT 
            Id, 
            Nombre, 
            FechaNacimiento, 
            Sexo
        FROM dbo.Usuario
        WHERE @Id IS NULL OR Id = @Id
        ORDER BY Nombre;

        RETURN;
    END

    IF @Accion = 'U'
    BEGIN
        UPDATE dbo.Usuario
            SET 
                Nombre = @Nombre,
                FechaNacimiento = @FechaNacimiento,
                Sexo = @Sexo
        WHERE Id = @Id;

        SELECT @@ROWCOUNT AS FilasAfectadas;

        RETURN;
    END

    IF @Accion = 'D'
    BEGIN
        DELETE FROM dbo.Usuario 
        WHERE Id = @Id;

        SELECT @@ROWCOUNT AS FilasAfectadas;
        RETURN;
    END;

    THROW 50001, N'Acción no válida. Use C, R, U o D.', 1;
END
GO
