using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using ForumDlaGraczy.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForumDlaGraczy.Controllers;

public class WatkiController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<UzytkownikAplikacjiModel> _userManager;

    public WatkiController(
        ApplicationDbContext context,
        UserManager<UzytkownikAplikacjiModel> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Spis kategorii i podforów z bazy (GET: /Watki)
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Podfora = await _context.Podfora.ToListAsync();
        var kategorie = await _context.Kategorie.ToListAsync();
        return View(kategorie);
    }

    // Lista wątków w wybranym podforum (GET: /Watki/Lista?podforumId=1)
    [HttpGet]
    public async Task<IActionResult> Lista(int podforumId)
    {
        var podforum = await _context.Podfora.FirstOrDefaultAsync(p => p.Id == podforumId);
        if (podforum == null)
        {
            return NotFound();
        }

        ViewBag.Podforum = podforum;

        var watki = await _context.Topics
            .Include(w => w.Autor)
            .Include(w => w.Posty)
            .Where(w => w.PodforumId == podforumId)
            .OrderByDescending(w => w.CzyPrzypiety)
            .ThenByDescending(w => w.DataUtworzenia)
            .ToListAsync();

        return View(watki);
    }

    // Szczegóły wątku i lista odpowiedzi ze stronicowaniem 
    [HttpGet]
    public async Task<IActionResult> Szczegoly(int id, int strona = 1, int? odpowiedzId = null)
    {
        if (strona < 1) strona = 1;

        var watek = await _context.Topics
            .Include(w => w.Autor)
            .Include(w => w.Podforum)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (watek == null)
        {
            return NotFound();
        }

        // Odczytujemy ustawienie użytkownika (domyślnie 10 wiadomości na stronę)
        int naStrone = 10;
        if (User.Identity?.IsAuthenticated == true)
        {
            var uzytkownik = await _userManager.GetUserAsync(User);
            if (uzytkownik != null && uzytkownik.WiadomosciNaStrone > 0)
            {
                naStrone = uzytkownik.WiadomosciNaStrone;
            }
        }

        int laczniePostow = await _context.Posts.CountAsync(p => p.WatekId == id);

        // Jeżeli administrator przechodzi ze zgłoszenia,
        // ustalamy stronę, na której znajduje się odpowiedź.
        if (odpowiedzId.HasValue)
        {
            var zgloszonaOdpowiedz = await _context.Posts
                .FirstOrDefaultAsync(p => p.Id == odpowiedzId && p.WatekId == id);

            if (zgloszonaOdpowiedz == null)
            {
                return NotFound();
            }

            int poprzedniePosty = await _context.Posts
                .CountAsync(p => p.WatekId == id &&
                    (p.DataUtworzenia < zgloszonaOdpowiedz.DataUtworzenia ||
                    (p.DataUtworzenia == zgloszonaOdpowiedz.DataUtworzenia &&
                     p.Id < zgloszonaOdpowiedz.Id)));

            strona = (poprzedniePosty / naStrone) + 1;
        }

        int liczbaStron = Math.Max(1, (int)Math.Ceiling(laczniePostow / (double)naStrone));

        if (strona > liczbaStron)
        {
            strona = liczbaStron;
        }

        ViewBag.OdpowiedzId = odpowiedzId;

        var posty = await _context.Posts
            .Include(p => p.Autor)
            .Where(p => p.WatekId == id)
            .OrderBy(p => p.DataUtworzenia)
            .ThenBy(p => p.Id)
            .Skip((strona - 1) * naStrone)
            .Take(naStrone)
            .ToListAsync();

        watek.Posty = posty;

        ViewBag.AktualnaStrona = strona;
        ViewBag.LiczbaStron = liczbaStron;

        // Zliczamy odsłonę tylko na pierwszej stronie
        if (strona == 1)
        {
            watek.LiczbaOdslon++;
            await _context.SaveChangesAsync();
        }

        return View(watek);
    }

    // Formularz nowego wątku (tylko zalogowani)
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Nowy(int podforumId)
    {
        var podforum = await _context.Podfora.FirstOrDefaultAsync(p => p.Id == podforumId);
        if (podforum == null)
        {
            return NotFound();
        }

        ViewBag.PodforumNazwa = podforum.Nazwa;
        return View(new NowyWatekViewModel { PodforumId = podforumId });
    }

    // Zapis nowego wątku i pierwszego posta do bazy
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Nowy(NowyWatekViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        var watek = new WatekModel
        {
            Tytul = model.Tytul,
            PodforumId = model.PodforumId,
            UzytkownikAplikacjiId = userId,
            DataUtworzenia = DateTime.Now
        };

        var pierwszyPost = new OdpowiedzModel
        {
            Tresc = model.Tresc,
            UzytkownikAplikacjiId = userId,
            DataUtworzenia = DateTime.Now,
            Temat = watek
        };

        _context.Topics.Add(watek);
        _context.Posts.Add(pierwszyPost);
        await _context.SaveChangesAsync();

        await AktualizujRangeUzytkownika(userId);

        return RedirectToAction("Szczegoly", new { id = watek.Id });
    }

    // Dodanie odpowiedzi do istniejącego wątku
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DodajOdpowiedz(int watekId, string tresc)
    {
        if (string.IsNullOrWhiteSpace(tresc))
        {
            TempData["Blad"] = "Treść odpowiedzi nie może być pusta.";
            return RedirectToAction("Szczegoly", new { id = watekId });
        }

        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        var odpowiedz = new OdpowiedzModel
        {
            WatekId = watekId,
            Tresc = tresc,
            UzytkownikAplikacjiId = userId,
            DataUtworzenia = DateTime.Now
        };

        _context.Posts.Add(odpowiedz);
        await _context.SaveChangesAsync();
        await AktualizujRangeUzytkownika(userId);
        return RedirectToAction("Szczegoly", new { id = watekId });
    }

    // Automatyczna aktualizacja rangi użytkownika
    private async Task AktualizujRangeUzytkownika(string userId)
    {
        int liczbaPostow = await _context.Posts
            .CountAsync(p => p.UzytkownikAplikacjiId == userId);

        var ranga = await _context.Rangi
            .Where(r => r.WymaganaLiczbaPostow <= liczbaPostow)
            .OrderByDescending(r => r.WymaganaLiczbaPostow)
            .FirstOrDefaultAsync();

        if (ranga != null)
        {
            var uzytkownik = await _userManager.FindByIdAsync(userId);

            if (uzytkownik != null)
            {
                uzytkownik.RangaId = ranga.Id;
                await _context.SaveChangesAsync();
            }
        }
    }
}
