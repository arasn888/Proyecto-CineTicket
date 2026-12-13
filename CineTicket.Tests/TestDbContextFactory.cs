using CineTicket.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CineTicket.Tests;

/// <summary>
/// Crea instancias de CineTicketContext usando el proveedor InMemory de EF Core,
/// para poder probar la lógica de acceso a datos (queries, índices, reglas de
/// disponibilidad) sin depender de una instancia real de SQL Server.
/// Cada prueba recibe una base de datos aislada (nombre único por Guid).
/// </summary>
public static class TestDbContextFactory
{
    public static CineTicketContext Crear(bool usarSqlite = false)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CineTicketContext>()
            .EnableSensitiveDataLogging();

        if (usarSqlite)
        {
            optionsBuilder.UseSqlite("Data Source=:memory:");
            var sqliteDb = new CineTicketContext(optionsBuilder.Options);
            sqliteDb.Database.OpenConnection();
            sqliteDb.Database.EnsureCreated();
            return sqliteDb;
        }

        optionsBuilder.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString());
        return new CineTicketContext(optionsBuilder.Options);
    }

    /// <summary>
    /// Crea un contexto ya poblado con: 1 rol, 1 usuario, 1 género, 1 película,
    /// 1 sala con 2 asientos (A1, A2) y 1 función. Devuelve las entidades clave
    /// para que cada prueba las use directamente.
    /// </summary>
    public static (CineTicketContext Db, Funcione Funcion, Asiento AsientoA1, Asiento AsientoA2, Usuario Usuario)
        CrearConDatosBase(bool usarSqlite = false)
    {
        var db = Crear(usarSqlite);

        var rol = new Role { IdRol = 1, NombreRol = "Cliente" };
        var usuario = new Usuario
        {
            IdUsuario = 1,
            Nombres = "Ana",
            Apellidos = "Torres",
            Correo = "ana@test.com",
            Clave = "hash",
            IdRol = 1,
            Estado = true
        };
        var genero = new Genero { IdGenero = 1, Nombre = "Acción" };
        var pelicula = new Pelicula
        {
            IdPelicula = 1,
            Titulo = "Película de prueba",
            DuracionMin = 120,
            Clasificacion = "PG-13",
            IdGenero = 1,
            Estado = true,
            Idioma = "Doblada"
        };
        var sala = new Sala { IdSala = 1, Nombre = "Sala 1", Capacidad = 2, Tipo = "2D" };
        var asientoA1 = new Asiento { IdAsiento = 1, IdSala = 1, Fila = "A", Numero = 1 };
        var asientoA2 = new Asiento { IdAsiento = 2, IdSala = 1, Fila = "A", Numero = 2 };
        var funcion = new Funcione
        {
            IdFuncion = 1,
            IdPelicula = 1,
            IdSala = 1,
            Fecha = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            Hora = new TimeOnly(20, 0),
            PrecioEntrada = 15.00m
        };

        if (!usarSqlite)
            db.Roles.Add(rol);
        db.Usuarios.Add(usuario);
        db.Generos.Add(genero);
        db.Peliculas.Add(pelicula);
        db.Salas.Add(sala);
        db.Asientos.AddRange(asientoA1, asientoA2);
        db.Funciones.Add(funcion);
        db.SaveChanges();

        return (db, funcion, asientoA1, asientoA2, usuario);
    }
}
