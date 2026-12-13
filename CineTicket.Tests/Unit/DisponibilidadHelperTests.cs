using CineTicket.Web.Helpers;
using CineTicket.Web.Models;
using Xunit;

namespace CineTicket.Tests.Unit;

public class DisponibilidadHelperTests
{
    [Fact]
    public void AsientoConVentaConfirmada_DebeFigurarComoOcupado()
    {
        var (db, funcion, asientoA1, _, usuario) = TestDbContextFactory.CrearConDatosBase();

        var venta = new Venta { IdUsuario = usuario.IdUsuario, FechaVenta = DateTime.Now, Total = 15, Estado = "CONFIRMADA" };
        db.Ventas.Add(venta);
        db.SaveChanges();
        db.DetalleVenta.Add(new DetalleVentum { IdVenta = venta.IdVenta, IdFuncion = funcion.IdFuncion, IdAsiento = asientoA1.IdAsiento, Precio = 15 });
        db.SaveChanges();

        var ocupados = DisponibilidadHelper.AsientosOcupados(db, funcion.IdFuncion).ToList();

        Assert.Contains(asientoA1.IdAsiento, ocupados);
    }

    [Fact]
    public void AsientoConVentaPendienteReciente_DebeFigurarComoOcupado()
    {
        var (db, funcion, asientoA1, _, usuario) = TestDbContextFactory.CrearConDatosBase();

        var venta = new Venta { IdUsuario = usuario.IdUsuario, FechaVenta = DateTime.Now.AddMinutes(-2), Total = 15, Estado = "PENDIENTE" };
        db.Ventas.Add(venta);
        db.SaveChanges();
        db.DetalleVenta.Add(new DetalleVentum { IdVenta = venta.IdVenta, IdFuncion = funcion.IdFuncion, IdAsiento = asientoA1.IdAsiento, Precio = 15 });
        db.SaveChanges();

        var ocupados = DisponibilidadHelper.AsientosOcupados(db, funcion.IdFuncion).ToList();

        Assert.Contains(asientoA1.IdAsiento, ocupados);
    }

    [Fact]
    public void AsientoConVentaPendienteVencida_DebeFigurarComoDisponible()
    {
        // Una compra PENDIENTE que superó los 15 minutos de reserva ya no debe
        // bloquear el asiento (el servicio de limpieza la eliminará luego).
        var (db, funcion, asientoA1, _, usuario) = TestDbContextFactory.CrearConDatosBase();

        var venta = new Venta
        {
            IdUsuario = usuario.IdUsuario,
            FechaVenta = DateTime.Now.AddMinutes(-DisponibilidadHelper.MINUTOS_EXPIRACION_PENDIENTE - 5),
            Total = 15,
            Estado = "PENDIENTE"
        };
        db.Ventas.Add(venta);
        db.SaveChanges();
        db.DetalleVenta.Add(new DetalleVentum { IdVenta = venta.IdVenta, IdFuncion = funcion.IdFuncion, IdAsiento = asientoA1.IdAsiento, Precio = 15 });
        db.SaveChanges();

        var ocupados = DisponibilidadHelper.AsientosOcupados(db, funcion.IdFuncion).ToList();

        Assert.DoesNotContain(asientoA1.IdAsiento, ocupados);
    }

    [Fact]
    public void AsientoSinNingunaVenta_DebeFigurarComoDisponible()
    {
        var (db, funcion, _, asientoA2, _) = TestDbContextFactory.CrearConDatosBase();

        var ocupados = DisponibilidadHelper.AsientosOcupados(db, funcion.IdFuncion).ToList();

        Assert.DoesNotContain(asientoA2.IdAsiento, ocupados);
    }

    [Fact]
    public void AsientosOcupados_NoDebeMezclarAsientosDeOtraFuncion()
    {
        var (db, funcion, asientoA1, _, usuario) = TestDbContextFactory.CrearConDatosBase();

        var otraFuncion = new Funcione
        {
            IdFuncion = 2,
            IdPelicula = funcion.IdPelicula,
            IdSala = funcion.IdSala,
            Fecha = funcion.Fecha,
            Hora = new TimeOnly(22, 0),
            PrecioEntrada = 15
        };
        db.Funciones.Add(otraFuncion);
        var venta = new Venta { IdUsuario = usuario.IdUsuario, FechaVenta = DateTime.Now, Total = 15, Estado = "CONFIRMADA" };
        db.Ventas.Add(venta);
        db.SaveChanges();
        // El asiento A1 se vende para la OTRA función, no para "funcion"
        db.DetalleVenta.Add(new DetalleVentum { IdVenta = venta.IdVenta, IdFuncion = otraFuncion.IdFuncion, IdAsiento = asientoA1.IdAsiento, Precio = 15 });
        db.SaveChanges();

        var ocupadosFuncionOriginal = DisponibilidadHelper.AsientosOcupados(db, funcion.IdFuncion).ToList();

        Assert.DoesNotContain(asientoA1.IdAsiento, ocupadosFuncionOriginal);
    }
}
