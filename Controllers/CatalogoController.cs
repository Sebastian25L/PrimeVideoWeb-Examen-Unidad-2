using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoWeb.Data;

namespace PrimeVideoWeb.Controllers;

[Authorize]
public class CatalogoController : Controller
{
    private readonly PrimeVideoContext _context;

    public CatalogoController(PrimeVideoContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? buscar, string? tipo, int pagina = 1)
{
    const int tamanoPagina = 20;

    var query = _context.Contents.AsNoTracking().AsQueryable();

    if (!string.IsNullOrWhiteSpace(buscar))
        query = query.Where(c => EF.Functions.ILike(c.Title, $"%{buscar}%"));

    if (!string.IsNullOrWhiteSpace(tipo))
        query = query.Where(c => c.ContentType == tipo);

    int total = await query.CountAsync();
    int totalPaginas = (int)Math.Ceiling(total / (double)tamanoPagina);
    if (pagina < 1) pagina = 1;
    if (totalPaginas > 0 && pagina > totalPaginas) pagina = totalPaginas;

    var lista = await query
        .OrderBy(c => c.Title)
        .Skip((pagina - 1) * tamanoPagina)
        .Take(tamanoPagina)
        .ToListAsync();

    ViewBag.Buscar = buscar;
    ViewBag.Tipo = tipo;
    ViewBag.Pagina = pagina;
    ViewBag.TotalPaginas = totalPaginas;
    ViewBag.Total = total;
    ViewBag.Tipos = await _context.Contents
        .Select(c => c.ContentType).Distinct().OrderBy(t => t).ToListAsync();

    return View(lista);
}

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var contenido = await _context.Contents
            .AsNoTracking()
            .Include(c => c.Genres)
            .Include(c => c.Countries)
            .Include(c => c.ContentPeople).ThenInclude(cp => cp.Person)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contenido == null) return NotFound();
        return View(contenido);
    }
}