/* Procedimientos almacenados de CineTicket.
   Se crean automaticamente con la migracion CreateStoredProcedures.
   Este script es para ejecutarlos a mano (por ejemplo, en el panel SQL del hosting).
   Es seguro ejecutarlo varias veces (CREATE OR ALTER). */

CREATE OR ALTER PROCEDURE sp_Usuarios_Insertar
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Correo VARCHAR(150),
    @Clave VARCHAR(255),
    @IdRol INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Usuarios (Nombres, Apellidos, Correo, Clave, IdRol)
    VALUES (@Nombres, @Apellidos, @Correo, @Clave, @IdRol);
END
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Actualizar
    @IdUsuario INT,
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Correo VARCHAR(150),
    @IdRol INT,
    @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Usuarios
    SET Nombres = @Nombres, Apellidos = @Apellidos, Correo = @Correo,
        IdRol = @IdRol, Estado = @Estado
    WHERE IdUsuario = @IdUsuario;
END
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Eliminar
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Usuarios SET Estado = 0 WHERE IdUsuario = @IdUsuario;
END
GO

CREATE OR ALTER PROCEDURE sp_Generos_Insertar
    @Nombre VARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Generos (Nombre) VALUES (@Nombre);
END
GO

CREATE OR ALTER PROCEDURE sp_Generos_Actualizar
    @IdGenero INT,
    @Nombre VARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Generos SET Nombre = @Nombre WHERE IdGenero = @IdGenero;
END
GO

CREATE OR ALTER PROCEDURE sp_Generos_Eliminar
    @IdGenero INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Generos WHERE IdGenero = @IdGenero;
END
GO

CREATE OR ALTER PROCEDURE sp_Peliculas_Insertar
    @Titulo VARCHAR(150),
    @Sinopsis VARCHAR(1000) = NULL,
    @DuracionMin INT,
    @Clasificacion VARCHAR(10),
    @IdGenero INT,
    @ImagenUrl VARCHAR(300) = NULL,
    @Idioma NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Peliculas (Titulo, Sinopsis, DuracionMin, Clasificacion, IdGenero, ImagenUrl, Idioma)
    VALUES (@Titulo, @Sinopsis, @DuracionMin, @Clasificacion, @IdGenero, @ImagenUrl, @Idioma);
END
GO

CREATE OR ALTER PROCEDURE sp_Peliculas_Actualizar
    @IdPelicula INT,
    @Titulo VARCHAR(150),
    @Sinopsis VARCHAR(1000) = NULL,
    @DuracionMin INT,
    @Clasificacion VARCHAR(10),
    @IdGenero INT,
    @ImagenUrl VARCHAR(300) = NULL,
    @Idioma NVARCHAR(20),
    @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Peliculas
    SET Titulo = @Titulo, Sinopsis = @Sinopsis, DuracionMin = @DuracionMin,
        Clasificacion = @Clasificacion, IdGenero = @IdGenero, ImagenUrl = @ImagenUrl,
        Idioma = @Idioma, Estado = @Estado
    WHERE IdPelicula = @IdPelicula;
END
GO

CREATE OR ALTER PROCEDURE sp_Peliculas_Eliminar
    @IdPelicula INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Peliculas SET Estado = 0 WHERE IdPelicula = @IdPelicula;
END
GO

CREATE OR ALTER PROCEDURE sp_Salas_Insertar
    @Nombre VARCHAR(50),
    @Capacidad INT,
    @Tipo VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Salas (Nombre, Capacidad, Tipo) VALUES (@Nombre, @Capacidad, @Tipo);
END
GO

CREATE OR ALTER PROCEDURE sp_Salas_Actualizar
    @IdSala INT,
    @Nombre VARCHAR(50),
    @Capacidad INT,
    @Tipo VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Salas SET Nombre = @Nombre, Capacidad = @Capacidad, Tipo = @Tipo
    WHERE IdSala = @IdSala;
END
GO

CREATE OR ALTER PROCEDURE sp_Salas_Eliminar
    @IdSala INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
        DELETE FROM Asientos WHERE IdSala = @IdSala;
        DELETE FROM Salas WHERE IdSala = @IdSala;
    COMMIT TRANSACTION;
END
GO

