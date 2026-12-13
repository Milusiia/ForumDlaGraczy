using ForumDlaGraczy.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ForumDlaGraczy.Controllers;

public class SzukajController : Controller
{
    private readonly ApplicationDbContext _context;

    public SzukajController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Wyszukiwanie wiadomości (GET: /Szukaj?q=minecraft&kategoriaId=1&podforumId=2)
    [HttpGet]
    public async Task<IActionResult> Index(string? q, int? kategoriaId, int? podforumId)
    {
        var kategorie = await _context.Kategorie.OrderBy(k => k.Nazwa).ToListAsync();
        var podforaQuery = _context.Podfora.AsQueryable();
        if (kategoriaId.HasValue)
        {
            podforaQuery = podforaQuery.Where(p => p.KategoriaForumId == kategoriaId.Value);
        }

        var podfora = await podforaQuery.OrderBy(p => p.Nazwa).ToListAsync();

        ViewBag.Kategorie = new SelectList(kategorie, "Id", "Nazwa", kategoriaId);
        ViewBag.Podfora = new SelectList(podfora, "Id", "Nazwa", podforumId);
        ViewBag.Zapytanie = q;
        ViewBag.KategoriaId = kategoriaId;
        ViewBag.PodforumId = podforumId;

        bool czySzukano = !string.IsNullOrWhiteSpace(q) || kategoriaId.HasValue || podforumId.HasValue;
        ViewBag.CzySzukano = czySzukano;

        if (!czySzukano)
        {
            return View(new List<Models.OdpowiedzModel>());
        }

        var query = _context.Posts
            .Include(p => p.Autor)
            .Include(p => p.Temat)
                .ThenInclude(t => t!.Podforum)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(p =>
                p.Tresc.Contains(q) ||
                (p.Temat != null && p.Temat.Tytul.Contains(q)) ||
                (p.Temat != null && p.Temat.Podforum != null && p.Temat.Podforum.Nazwa.Contains(q)));
        }

        if (podforumId.HasValue)
        {
            query = query.Where(p => p.Temat != null && p.Temat.PodforumId == podforumId.Value);
        }
        else if (kategoriaId.HasValue)
        {
            var idPodforowKategorii = await _context.Podfora
                .Where(p => p.KategoriaForumId == kategoriaId.Value)
                .Select(p => p.Id)
                .ToListAsync();

            query = query.Where(p => p.Temat != null && idPodforowKategorii.Contains(p.Temat.PodforumId));
        }

        var wyniki = await query
            .OrderByDescending(p => p.DataUtworzenia)
            .ToListAsync();

        return View(wyniki);
    }
}
