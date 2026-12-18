using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoWeb.Data;
using PrimeVideoWeb.Models;

namespace PrimeVideoWeb.Controllers;

[Authorize(Roles = "Administrador")]
public class ReportesController : Controller
{
    private readonly PrimeVideoContext _context;

    public ReportesController(PrimeVideoContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new ReportesViewModel();

        // Reporte A
        vm.Distribucion = await _context.Contents
            .GroupBy(c => c.ContentType)
            .Select(g => new ReporteTipo { Tipo = g.Key, Cantidad = g.Count() })
            .OrderByDescending(r => r.Cantidad)
            .ToListAsync();

        vm.Total = vm.Distribucion.Sum(d => d.Cantidad);

        // Reporte B
        vm.TopAnios = await _context.Contents
            .Where(c => c.ReleaseYear != null)
            .GroupBy(c => c.ReleaseYear!.Value)
            .Select(g => new ReporteAnio
            {
                Anio = g.Key,
                Cantidad = g.Count(),
                Peliculas = g.Count(c => c.ContentType == "MOVIE"),
                Series = g.Count(c => c.ContentType == "TV_SHOW")
            })
            .OrderByDescending(r => r.Cantidad)
            .ThenByDescending(r => r.Anio)
            .Take(5)
            .ToListAsync();

        return View(vm);
    }
}