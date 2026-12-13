using CineTicket.Web.Helpers;
using CineTicket.Web.Models;
using Xunit;

namespace CineTicket.Tests.Integration;

/// <summary>
/// Prueba de integración de extremo a extremo (a nivel de datos) del ciclo de
/// vida de una compra: reservar (PENDIENTE) -> confirmar pago (CONFIRMADA) ->
/// cancelar -> el asiento vuelve a estar disponible. Ejercita en conjunto los
/// modelos Venta/DetalleVenta/Funcion/Asiento y el helper de disponibilidad,
/// tal como ocurre en CarritoController.
/// </summary>
public class CompraFlowIntegrationTests
{
    [Fact]
    public void FlujoCompleto_ReservarConfirmarYCancelar_LiberaElAsiento()
    {
        var (db, funcion, asientoA1, _, usuario) = TestDbContextFactory.CrearConDatosBase();

        // 1) Reservar (estado PENDIENTE), igual que CarritoController.Confirmar()
        var venta = new Venta
        {
            IdUsuario = usuario.IdUsuario,
            FechaVenta = DateTime.Now,
            Total = funcion.PrecioEntrada,
            Estado = "PENDIENTE"
        };
        db.Ventas.Add(venta);
        db.SaveChanges();
        db.DetalleVenta.Add(new DetalleVentum
        {
            IdVenta = venta.IdVenta,
            IdFuncion = funcion.IdFuncion,
            IdAsiento = asientoA1.IdAsiento,
            Precio = funcion.PrecioEntrada
        });
        db.SaveChanges();

        Assert.Contains(asientoA1.IdAsiento, DisponibilidadHelper.AsientosOcupados(db, funcion.IdFuncion).ToList());

        // 2) Confirmar pago, igual que CarritoController.ConfirmarPago()
        venta.Estado = "CONFIRMADA";
        db.SaveChanges();

        Assert.Contains(asientoA1.IdAsiento, DisponibilidadHelper.AsientosOcupados(db, funcion.IdFuncion).ToList());

        // 3) Cancelar la compra confirmada, igual que CarritoController.CancelarConfirmada()
        db.DetalleVenta.RemoveRange(venta.DetalleVenta);
        venta.Estado = "CANCELADA";
        db.SaveChanges();

        // El asiento debe quedar disponible nuevamente para otros clientes.
        Assert.DoesNotContain(asientoA1.IdAsiento, DisponibilidadHelper.AsientosOcupados(db, funcion.IdFuncion).ToList());
    }

    [Fact]
    public void DosClientesNoPuedenComprarElMismoAsientoDisponibleALaVez()
    {
        var (db, funcion, asientoA1, _, usuario) = TestDbContextFactory.CrearConDatosBase();

        // Cliente 1 reserva el asiento A1.
        var venta1 = new Venta { IdUsuario = usuario.IdUsuario, FechaVenta = DateTime.Now, Total = funcion.PrecioEntrada, Estado = "PENDIENTE" };
        db.Ventas.Add(venta1);
        db.SaveChanges();
        db.DetalleVenta.Add(new DetalleVentum { IdVenta = venta1.IdVenta, IdFuncion = funcion.IdFuncion, IdAsiento = asientoA1.IdAsiento, Precio = funcion.PrecioEntrada });
        db.SaveChanges();

        // Antes de intentar guardar, CarritoController.Confirmar() primero
        // consulta DisponibilidadHelper: el asiento ya debe figurar ocupado
        // para el segundo cliente, evitando que su compra llegue a guardarse.
        bool disponibleParaCliente2 = !DisponibilidadHelper.AsientosOcupados(db, funcion.IdFuncion).ToList().Contains(asientoA1.IdAsiento);

        Assert.False(disponibleParaCliente2);
    }
}
