using CineTicket.Web.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CineTicket.Tests.Integration;

/// <summary>
/// Prueba de integración: valida, contra el modelo de EF Core completo
/// (DbContext + configuración de índices en CineTicketContext), que la
/// restricción única UQ_DetalleVenta_Funcion_Asiento definida en la migración
/// AddUniqueIndexDetalleVentaAsiento realmente impide que dos filas de
/// DetalleVenta ocupen el mismo asiento en la misma función, incluso si el
/// código de la aplicación no lo revisó a tiempo (por ejemplo, por una
/// condición de carrera entre dos compras simultáneas).
/// </summary>
public class AsientoUnicoIntegrationTests
{
    [Fact]
    public void NoSePuedeInsertarDosDetallesParaElMismoAsientoYFuncion()
    {
        var datos = TestDbContextFactory.CrearConDatosBase(usarSqlite: true);
        using var db = datos.Db;
        var funcion = datos.Funcion;
        var asientoA1 = datos.AsientoA1;
        var usuario = datos.Usuario;

        var venta1 = new Venta { IdUsuario = usuario.IdUsuario, FechaVenta = DateTime.Now, Total = 15, Estado = "CONFIRMADA" };
        var venta2 = new Venta { IdUsuario = usuario.IdUsuario, FechaVenta = DateTime.Now, Total = 15, Estado = "CONFIRMADA" };
        db.Ventas.AddRange(venta1, venta2);
        db.SaveChanges();

        // Primera venta del asiento: debe funcionar sin problema.
        db.DetalleVenta.Add(new DetalleVentum { IdVenta = venta1.IdVenta, IdFuncion = funcion.IdFuncion, IdAsiento = asientoA1.IdAsiento, Precio = 15 });
        db.SaveChanges();

        // Segunda venta del MISMO asiento en la MISMA función: debe ser rechazada
        // por el índice único, simulando la condición de carrera de dos usuarios
        // confirmando al mismo tiempo.
        db.DetalleVenta.Add(new DetalleVentum { IdVenta = venta2.IdVenta, IdFuncion = funcion.IdFuncion, IdAsiento = asientoA1.IdAsiento, Precio = 15 });

        Assert.Throws<DbUpdateException>(() => db.SaveChanges());
    }

    [Fact]
    public void SePuedeVenderElMismoAsientoEnFuncionesDistintas()
    {
        var datos = TestDbContextFactory.CrearConDatosBase(usarSqlite: true);
        using var db = datos.Db;
        var funcion = datos.Funcion;
        var asientoA1 = datos.AsientoA1;
        var usuario = datos.Usuario;
        var otraFuncion = new Funcione
        {
            IdFuncion = 2,
            IdPelicula = funcion.IdPelicula,
            IdSala = funcion.IdSala,
            Fecha = funcion.Fecha.AddDays(1),
            Hora = funcion.Hora,
            PrecioEntrada = funcion.PrecioEntrada
        };
        db.Funciones.Add(otraFuncion);

        var venta1 = new Venta { IdUsuario = usuario.IdUsuario, FechaVenta = DateTime.Now, Total = 15, Estado = "CONFIRMADA" };
        var venta2 = new Venta { IdUsuario = usuario.IdUsuario, FechaVenta = DateTime.Now, Total = 15, Estado = "CONFIRMADA" };
        db.Ventas.AddRange(venta1, venta2);
        db.SaveChanges();

        db.DetalleVenta.Add(new DetalleVentum { IdVenta = venta1.IdVenta, IdFuncion = funcion.IdFuncion, IdAsiento = asientoA1.IdAsiento, Precio = 15 });
        db.DetalleVenta.Add(new DetalleVentum { IdVenta = venta2.IdVenta, IdFuncion = otraFuncion.IdFuncion, IdAsiento = asientoA1.IdAsiento, Precio = 15 });

        // No debe lanzar excepción: es el mismo asiento físico pero en funciones distintas.
        var excepcion = Record.Exception(() => db.SaveChanges());
        Assert.Null(excepcion);
    }
}
