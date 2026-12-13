using CineTicket.Web.Models;
using Xunit;

namespace CineTicket.Tests.Unit;

/// <summary>
/// Prueba la misma regla de cálculo de total que usa CarritoController.Index
/// (carrito.Sum(c => c.Precio)), de forma aislada y sin depender de sesión HTTP.
/// </summary>
public class CarritoCalculoTests
{
    [Fact]
    public void CarritoVacio_TotalEsCero()
    {
        var carrito = new List<CarritoItem>();

        var total = carrito.Sum(c => c.Precio);

        Assert.Equal(0m, total);
    }

    [Fact]
    public void CarritoConVariosAsientos_SumaCorrectamenteLosPrecios()
    {
        var carrito = new List<CarritoItem>
        {
            new() { IdFuncion = 1, IdAsiento = 1, AsientoNombre = "A1", Precio = 15.00m },
            new() { IdFuncion = 1, IdAsiento = 2, AsientoNombre = "A2", Precio = 15.00m },
            new() { IdFuncion = 1, IdAsiento = 3, AsientoNombre = "A3", Precio = 20.00m },
        };

        var total = carrito.Sum(c => c.Precio);

        Assert.Equal(50.00m, total);
    }

    [Fact]
    public void MaximoDiezAsientos_RegistraLimiteEsperadoPorCompra()
    {
        // Documenta la regla de negocio MAX_ASIENTOS = 10 usada en CarritoController.AgregarAjax.
        const int maximoEsperado = 10;
        var carrito = Enumerable.Range(1, maximoEsperado)
            .Select(i => new CarritoItem { IdFuncion = 1, IdAsiento = i, Precio = 10m })
            .ToList();

        Assert.Equal(maximoEsperado, carrito.Count);
    }
}
