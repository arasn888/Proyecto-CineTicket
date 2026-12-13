using CineTicket.Web.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineTicket.Web.Migrations
{
    /// <summary>
    /// Crea los procedimientos almacenados que usan los controladores de Usuarios,
    /// Generos, Peliculas y Salas. Usa CREATE OR ALTER, por lo que es seguro aplicarla
    /// en bases de datos donde los procedimientos ya existen.
    /// </summary>
    [DbContext(typeof(CineTicketContext))]
    [Migration("20261213000000_CreateStoredProcedures")]
    public partial class CreateStoredProcedures : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE sp_Usuarios_Eliminar
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Usuarios SET Estado = 0 WHERE IdUsuario = @IdUsuario;
END
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE sp_Generos_Insertar
    @Nombre VARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Generos (Nombre) VALUES (@Nombre);
END
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE sp_Generos_Actualizar
    @IdGenero INT,
    @Nombre VARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Generos SET Nombre = @Nombre WHERE IdGenero = @IdGenero;
END
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE sp_Generos_Eliminar
    @IdGenero INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Generos WHERE IdGenero = @IdGenero;
END
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE sp_Peliculas_Eliminar
    @IdPelicula INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Peliculas SET Estado = 0 WHERE IdPelicula = @IdPelicula;
END
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE sp_Salas_Insertar
    @Nombre VARCHAR(50),
    @Capacidad INT,
    @Tipo VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Salas (Nombre, Capacidad, Tipo) VALUES (@Nombre, @Capacidad, @Tipo);
END
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Usuarios_Insertar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Usuarios_Actualizar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Usuarios_Eliminar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Generos_Insertar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Generos_Actualizar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Generos_Eliminar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Peliculas_Insertar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Peliculas_Actualizar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Peliculas_Eliminar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Salas_Insertar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Salas_Actualizar;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_Salas_Eliminar;");
        }
    }
}
