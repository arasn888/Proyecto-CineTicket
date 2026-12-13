using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineTicket.Web.Migrations
{
    /// <inheritdoc />
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Se usa SQL condicional en lugar de InsertData porque 
            // puede aplicarse tanto sobre una base de datos nueva
            // (sin roles) como sobre una que ya tenía los roles cargados
            
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM Roles WHERE IdRol = 1)
                BEGIN
                    SET IDENTITY_INSERT Roles ON;
                    INSERT INTO Roles (IdRol, NombreRol) VALUES (1, 'Administrador');
                    SET IDENTITY_INSERT Roles OFF;
                END

                IF NOT EXISTS (SELECT 1 FROM Roles WHERE IdRol = 2)
                BEGIN
                    SET IDENTITY_INSERT Roles ON;
                    INSERT INTO Roles (IdRol, NombreRol) VALUES (2, 'Cliente');
                    SET IDENTITY_INSERT Roles OFF;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM Roles WHERE IdRol IN (1, 2) AND NOT EXISTS (SELECT 1 FROM Usuarios WHERE Usuarios.IdRol = Roles.IdRol);
            ");
        }
    }
}
