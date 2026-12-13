using System.Globalization;
using System.Text;
using CineTicket.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineTicket.Web.Controllers;

public class AsistenteController : Controller
{
    private readonly CineTicketContext _db;
    public AsistenteController(CineTicketContext db) => _db = db;

    public class PreguntaDto { public string Texto { get; set; } = ""; }
    public class RespuestaDto { public string Respuesta { get; set; } = ""; }

    [HttpPost]
    public async Task<IActionResult> Preguntar([FromBody] PreguntaDto dto)
    {
        string original = dto?.Texto ?? "";
        string texto = Normalizar(original);

        if (string.IsNullOrWhiteSpace(texto))
            return Json(new RespuestaDto { Respuesta = "¿Puedes escribir tu pregunta? Estoy aquí para ayudarte 🙂" });

        // 1) Saludos / cortesia
        if (ContieneAlguna(texto, "hola", "buenas", "buenos dias", "buenas tardes", "buenas noches", "que tal"))
            return Json(new RespuestaDto { Respuesta = "¡Hola! 👋 Soy el asistente de CineTicket. Puedo darte la cartelera de hoy, horarios de una película, o ayudarte con tu compra. ¿Qué necesitas?" });

        if (ContieneAlguna(texto, "gracias", "muchas gracias", "genial gracias"))
            return Json(new RespuestaDto { Respuesta = "¡De nada! 🍿 Si necesitas algo más, aquí estaré." });

        if (ContieneAlguna(texto, "chau", "adios", "hasta luego", "nos vemos", "bye"))
            return Json(new RespuestaDto { Respuesta = "¡Hasta pronto! Disfruta tu película 🎬" });

        // 2) Cartelera / películas en exhibición 
        if (ContieneAlguna(texto, "cartelera", "que peliculas hay", "peliculas en cartelera", "que estrenos hay", "que hay hoy"))
        {
            var titulos = await _db.Peliculas.Where(p => p.Estado)
                .OrderBy(p => p.Titulo).Select(p => p.Titulo).Take(8).ToListAsync();

            if (titulos.Count == 0)
                return Json(new RespuestaDto { Respuesta = "Por ahora no tengo películas activas en cartelera. Vuelve a consultarme más tarde 🎬" });

            string lista = string.Join("<br>", titulos.Select(t => "• " + t));
            return Json(new RespuestaDto { Respuesta = $"Esto es lo que tenemos en cartelera:<br>{lista}<br><br>Pregúntame por el horario de alguna, por ejemplo: <i>\"horarios de {titulos[0]}\"</i>." });
        }

        // 3) Horarios de una película específica (busca coincidencia de título en la BD)
        if (ContieneAlguna(texto, "horario", "hora", "funcion", "funciones") || texto.Contains("cuando dan"))
        {
            var pelicula = await BuscarPeliculaPorTexto(texto);
            if (pelicula != null)
            {
                var funciones = await _db.Funciones
                    .Include(f => f.IdSalaNavigation)
                    .Where(f => f.IdPelicula == pelicula.IdPelicula && f.Fecha >= DateOnly.FromDateTime(DateTime.Today))
                    .OrderBy(f => f.Fecha).ThenBy(f => f.Hora)
                    .Take(6)
                    .ToListAsync();

                if (funciones.Count == 0)
                    return Json(new RespuestaDto { Respuesta = $"Por ahora no tengo funciones programadas para <b>{pelicula.Titulo}</b>. Revisa la sección Cartelera más tarde." });

                string lista = string.Join("<br>", funciones.Select(f =>
                    $"• {f.Fecha:dd/MM} {f.Hora:HH\\:mm} — Sala {f.IdSalaNavigation.Nombre} ({f.IdSalaNavigation.Tipo}) — S/ {f.PrecioEntrada:0.00}"));
                return Json(new RespuestaDto { Respuesta = $"Funciones disponibles para <b>{pelicula.Titulo}</b>:<br>{lista}" });
            }
            return Json(new RespuestaDto { Respuesta = "¿De qué película quieres el horario? Escribe, por ejemplo: \"horarios de [nombre de la película]\", o revisa la <b>Cartelera</b> para ver todas." });
        }

        // 4) Precio de entradas (rango real desde funciones activas)
        if (ContieneAlguna(texto, "precio", "cuanto cuesta", "costo de la entrada", "vale la entrada"))
        {
            var precios = await _db.Funciones.Where(f => f.Fecha >= DateOnly.FromDateTime(DateTime.Today))
                .Select(f => f.PrecioEntrada).ToListAsync();
            if (precios.Count > 0)
                return Json(new RespuestaDto { Respuesta = $"El precio de las entradas varía según la función, entre S/ {precios.Min():0.00} y S/ {precios.Max():0.00}. Lo verás confirmado antes de pagar." });
            return Json(new RespuestaDto { Respuesta = "El precio depende de la función elegida; lo verás reflejado al seleccionar tus asientos." });
        }

        // 5) Base de conocimiento estática (procesos del sitio)
        var faq = BuscarEnBaseDeConocimiento(texto);
        if (faq != null)
            return Json(new RespuestaDto { Respuesta = faq });

        return Json(new RespuestaDto
        {
            Respuesta = "No tengo una respuesta exacta para eso todavía 🙈. Prueba preguntando por <b>cartelera</b>, <b>horarios de una película</b>, <b>cómo comprar</b>, <b>cancelar</b> o <b>precios</b>."
        });
    }

    // ---------- Motor de coincidencia ----------

    private static readonly (string[] Claves, string Respuesta)[] BaseConocimiento = new[]
    {
        (new[] { "cancelar", "cancelo", "cancelacion", "anular" },
         "Puedes cancelar desde <b>Mis Compras</b> si la función todavía no pasó. Los asientos quedan disponibles de inmediato para otros clientes."),
        (new[] { "comprar", "compra", "como compro", "adquirir entrada" },
         "Para comprar: entra a <b>Cartelera</b>, elige película y función, selecciona tus asientos y confirma. Tendrás 15 minutos para completar el pago."),
        (new[] { "pago", "pagar", "tarjeta", "metodo de pago" },
         "El pago se confirma dentro de la plataforma tras reservar tus asientos. Mientras esté en estado 'Pendiente', tienes 15 minutos para confirmarlo."),
        (new[] { "tiempo", "reserva", "15 minutos", "expira", "vence" },
         "Al elegir tus asientos, la compra queda en estado <b>Pendiente</b> por 15 minutos. Si no la confirmas, los asientos se liberan automáticamente."),
        (new[] { "registrar", "registro", "crear cuenta" },
         "Haz clic en <b>Ingresar</b> arriba y luego en la pestaña <b>Registrarse</b> para crear tu cuenta."),
        (new[] { "contrasena", "clave", "olvide", "recuperar" },
         "En la ventana de inicio de sesión pulsa <b>¿Olvidaste tu contraseña?</b> y te enviaremos un código a tu correo."),
        (new[] { "contacto", "telefono", "asesor", "ayuda humana" },
         "Puedes escribirnos a contacto@cineticket.com o llamar al 0800 345 123."),
        (new[] { "asiento doble", "mismo asiento", "dos personas mismo asiento" },
         "Un asiento nunca se vende dos veces para la misma función: el sistema lo bloquea automáticamente si otra persona ya lo reservó o compró."),
    };

    private static string? BuscarEnBaseDeConocimiento(string textoNormalizado)
    {
        foreach (var (claves, respuesta) in BaseConocimiento)
            if (claves.Any(textoNormalizado.Contains))
                return respuesta;
        return null;
    }

    private async Task<Pelicula?> BuscarPeliculaPorTexto(string textoNormalizado)
    {
        var activas = await _db.Peliculas.Where(p => p.Estado).ToListAsync();
        // Coincidencia por inclusión del título normalizado dentro del texto del usuario
        // (y viceversa), tolerando acentos/mayúsculas.
        return activas.FirstOrDefault(p =>
        {
            string t = Normalizar(p.Titulo);
            return textoNormalizado.Contains(t) || t.Contains(textoNormalizado);
        });
    }

    private static bool ContieneAlguna(string texto, params string[] claves) => claves.Any(texto.Contains);

    /// Quita acentos, pasa a minúsculas y colapsa espacios, para que "¿Qué Películas Hay?"
    /// y "que peliculas hay" se traten como el mismo texto.
    private static string Normalizar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return "";
        string descompuesto = texto.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in descompuesto)
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        return sb.ToString().Normalize(NormalizationForm.FormC).Trim();
    }
}
