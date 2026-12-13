using ClosedXML.Excel;
using CineTicket.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CineTicket.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class ReportesController : Controller
{
    private readonly CineTicketContext _db;
    private const int TAM_PAGINA = 10;

    public ReportesController(CineTicketContext db) => _db = db;

    // Construye la consulta filtrada de ventas confirmadas; se reutiliza tanto
    // para la vista paginada en pantalla como para las exportaciones (que traen
    // TODOS los registros que cumplen el filtro, sin paginar).
    private IQueryable<DetalleVentum> ConsultaVentas(DateTime? desde, DateTime? hasta, int? idPelicula, string? cliente)
    {
        var query = _db.DetalleVenta
            .Include(d => d.IdVentaNavigation).ThenInclude(v => v.IdUsuarioNavigation)
            .Include(d => d.IdFuncionNavigation).ThenInclude(f => f.IdPeliculaNavigation)
            .Include(d => d.IdAsientoNavigation)
            .Where(d => d.IdVentaNavigation.Estado == "CONFIRMADA")
            .AsQueryable();

        if (desde.HasValue)
            query = query.Where(d => d.IdVentaNavigation.FechaVenta >= desde.Value);
        if (hasta.HasValue)
            query = query.Where(d => d.IdVentaNavigation.FechaVenta <= hasta.Value.AddDays(1));
        if (idPelicula.HasValue)
            query = query.Where(d => d.IdFuncionNavigation.IdPelicula == idPelicula.Value);
        if (!string.IsNullOrWhiteSpace(cliente))
            query = query.Where(d =>
                d.IdVentaNavigation.IdUsuarioNavigation.Nombres.Contains(cliente) ||
                d.IdVentaNavigation.IdUsuarioNavigation.Apellidos.Contains(cliente) ||
                d.IdVentaNavigation.IdUsuarioNavigation.Correo.Contains(cliente));

        return query.OrderByDescending(d => d.IdVentaNavigation.FechaVenta);
    }

    public async Task<IActionResult> Ventas(DateTime? desde, DateTime? hasta, int? idPelicula, string? cliente, int page = 1)
    {
        var query = ConsultaVentas(desde, hasta, idPelicula, cliente);

        int totalRegistros = await query.CountAsync();
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)TAM_PAGINA));
        page = Math.Max(1, Math.Min(page, totalPaginas));

        var resultados = await query.Skip((page - 1) * TAM_PAGINA).Take(TAM_PAGINA).ToListAsync();
        decimal totalRecaudado = await query.SumAsync(d => (decimal?)d.Precio) ?? 0;

        ViewBag.Peliculas = await _db.Peliculas.OrderBy(p => p.Titulo).ToListAsync();
        ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
        ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");
        ViewBag.IdPelicula = idPelicula;
        ViewBag.Cliente = cliente;
        ViewBag.PaginaActual = page;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.TotalRecaudado = totalRecaudado;

        return View(resultados);
    }

    // ---------- Exportación a Excel (.xlsx) ----------
    public async Task<IActionResult> ExportarExcel(DateTime? desde, DateTime? hasta, int? idPelicula, string? cliente)
    {
        var datos = await ConsultaVentas(desde, hasta, idPelicula, cliente).ToListAsync();

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Reporte de Ventas");

        ws.Cell(1, 1).Value = "N° Venta";
        ws.Cell(1, 2).Value = "Fecha";
        ws.Cell(1, 3).Value = "Cliente";
        ws.Cell(1, 4).Value = "Correo";
        ws.Cell(1, 5).Value = "Película";
        ws.Cell(1, 6).Value = "Asiento";
        ws.Cell(1, 7).Value = "Precio (S/)";
        ws.Range(1, 1, 1, 7).Style.Font.Bold = true;
        ws.Range(1, 1, 1, 7).Style.Fill.BackgroundColor = XLColor.FromHtml("#E9ECEF");

        int fila = 2;
        foreach (var d in datos)
        {
            ws.Cell(fila, 1).Value = d.IdVenta;
            ws.Cell(fila, 2).Value = d.IdVentaNavigation.FechaVenta;
            ws.Cell(fila, 2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
            ws.Cell(fila, 3).Value = $"{d.IdVentaNavigation.IdUsuarioNavigation.Nombres} {d.IdVentaNavigation.IdUsuarioNavigation.Apellidos}";
            ws.Cell(fila, 4).Value = d.IdVentaNavigation.IdUsuarioNavigation.Correo;
            ws.Cell(fila, 5).Value = d.IdFuncionNavigation.IdPeliculaNavigation.Titulo;
            ws.Cell(fila, 6).Value = $"{d.IdAsientoNavigation.Fila}{d.IdAsientoNavigation.Numero}";
            ws.Cell(fila, 7).Value = d.Precio;
            fila++;
        }

        if (datos.Count > 0)
        {
            ws.Cell(fila, 6).Value = "TOTAL";
            ws.Cell(fila, 6).Style.Font.Bold = true;
            ws.Cell(fila, 7).FormulaA1 = $"SUM(G2:G{fila - 1})";
            ws.Cell(fila, 7).Style.Font.Bold = true;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;

        string nombreArchivo = $"reporte_ventas_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            nombreArchivo);
    }

    // ---------- Exportación a PDF ----------
    public async Task<IActionResult> ExportarPdf(DateTime? desde, DateTime? hasta, int? idPelicula, string? cliente)
    {
        var datos = await ConsultaVentas(desde, hasta, idPelicula, cliente).ToListAsync();
        decimal totalRecaudado = datos.Sum(d => d.Precio);

        QuestPDF.Settings.License = LicenseType.Community;

        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(col =>
                {
                    col.Item().Text("CineTicket - Reporte de Ventas").FontSize(16).Bold();
                    col.Item().Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Darken1);

                    var filtros = new List<string>();
                    if (desde.HasValue) filtros.Add($"Desde: {desde:dd/MM/yyyy}");
                    if (hasta.HasValue) filtros.Add($"Hasta: {hasta:dd/MM/yyyy}");
                    if (!string.IsNullOrWhiteSpace(cliente)) filtros.Add($"Cliente: {cliente}");
                    if (filtros.Count > 0)
                        col.Item().Text("Filtros aplicados: " + string.Join(" | ", filtros)).FontSize(8).Italic();
                });

                page.Content().PaddingTop(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(45); // N° Venta
                        columns.RelativeColumn(1.3f); // Fecha
                        columns.RelativeColumn(2); // Cliente
                        columns.RelativeColumn(2); // Pelicula
                        columns.ConstantColumn(55); // Asiento
                        columns.ConstantColumn(60); // Precio
                    });

                    table.Header(header =>
                    {
                        void CeldaHeader(string texto) =>
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text(texto).Bold();

                        CeldaHeader("N° Venta");
                        CeldaHeader("Fecha");
                        CeldaHeader("Cliente");
                        CeldaHeader("Película");
                        CeldaHeader("Asiento");
                        CeldaHeader("Precio");
                    });

                    foreach (var d in datos)
                    {
                        table.Cell().Padding(4).Text(d.IdVenta.ToString());
                        table.Cell().Padding(4).Text(d.IdVentaNavigation.FechaVenta.ToString("dd/MM/yyyy HH:mm"));
                        table.Cell().Padding(4).Text($"{d.IdVentaNavigation.IdUsuarioNavigation.Nombres} {d.IdVentaNavigation.IdUsuarioNavigation.Apellidos}");
                        table.Cell().Padding(4).Text(d.IdFuncionNavigation.IdPeliculaNavigation.Titulo);
                        table.Cell().Padding(4).Text($"{d.IdAsientoNavigation.Fila}{d.IdAsientoNavigation.Numero}");
                        table.Cell().Padding(4).Text($"S/ {d.Precio:0.00}");
                    }
                });

                page.Footer().Column(col =>
                {
                    col.Item().PaddingTop(8).AlignRight().Text($"Total de registros: {datos.Count}").FontSize(9).Bold();
                    col.Item().AlignRight().Text($"Total recaudado: S/ {totalRecaudado:0.00}").FontSize(10).Bold();
                    col.Item().AlignCenter().PaddingTop(6).Text(x =>
                    {
                        x.Span("Página ").FontSize(8);
                        x.CurrentPageNumber().FontSize(8);
                        x.Span(" de ").FontSize(8);
                        x.TotalPages().FontSize(8);
                    });
                });
            });
        });

        byte[] pdfBytes = documento.GeneratePdf();
        string nombreArchivo = $"reporte_ventas_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
        return File(pdfBytes, "application/pdf", nombreArchivo);
    }
}
