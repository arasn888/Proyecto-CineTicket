using CineTicket.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace CineTicket.Tests.Integration;

/// <summary>
/// Prueba de integración del AsistenteController: verifica que el motor de
/// coincidencia (normalización + palabras clave) y las consultas en vivo a
/// la base de datos (cartelera, horarios) devuelvan las respuestas esperadas.
/// </summary>
public class AsistenteControllerTests
{
    private static AsistenteController CrearControlador(out Web.Models.CineTicketContext db)
    {
        var (contexto, _, _, _, _) = TestDbContextFactory.CrearConDatosBase();
        db = contexto;
        return new AsistenteController(contexto);
    }

    private static string ObtenerRespuesta(IActionResult resultado)
    {
        var json = Assert.IsType<JsonResult>(resultado);
        var dto = Assert.IsType<AsistenteController.RespuestaDto>(json.Value);
        return dto.Respuesta;
    }

    [Fact]
    public async Task Saludo_RespondeConBienvenida()
    {
        var controller = CrearControlador(out _);

        var resultado = await controller.Preguntar(new AsistenteController.PreguntaDto { Texto = "Hola, buenas tardes" });

        Assert.Contains("Hola", ObtenerRespuesta(resultado));
    }

    [Fact]
    public async Task PreguntaTolerante_AAcentosYMayusculas_EncuentraLaMismaRespuesta()
    {
        var controller = CrearControlador(out _);

        var r1 = ObtenerRespuesta(await controller.Preguntar(new AsistenteController.PreguntaDto { Texto = "¿Cómo cancelo mi compra?" }));
        var r2 = ObtenerRespuesta(await controller.Preguntar(new AsistenteController.PreguntaDto { Texto = "como CANCELO mi compra" }));

        Assert.Equal(r1, r2);
        Assert.Contains("Mis Compras", r1);
    }

    [Fact]
    public async Task PreguntaPorCartelera_DevuelvePeliculaSembradaEnLaBD()
    {
        var controller = CrearControlador(out _);

        var respuesta = ObtenerRespuesta(await controller.Preguntar(new AsistenteController.PreguntaDto { Texto = "¿Qué películas hay en cartelera?" }));

        Assert.Contains("Película de prueba", respuesta);
    }

    [Fact]
    public async Task PreguntaPorHorariosDePeliculaExistente_ListaLaFuncionSembrada()
    {
        var controller = CrearControlador(out _);

        var respuesta = ObtenerRespuesta(await controller.Preguntar(new AsistenteController.PreguntaDto { Texto = "horarios de Película de prueba" }));

        Assert.Contains("Sala 1", respuesta);
    }

    [Fact]
    public async Task PreguntaSinCoincidencia_DevuelveRespuestaPorDefecto()
    {
        var controller = CrearControlador(out _);

        var respuesta = ObtenerRespuesta(await controller.Preguntar(new AsistenteController.PreguntaDto { Texto = "xkjhasdñl asdasd" }));

        Assert.Contains("No tengo una respuesta exacta", respuesta);
    }
}
