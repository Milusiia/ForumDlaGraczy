using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using ForumDlaGraczy.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ForumDlaGraczy.Controllers;

[Authorize]
public class WiadomosciController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<UzytkownikAplikacjiModel> _userManager;

    public WiadomosciController(
        ApplicationDbContext context,
        UserManager<UzytkownikAplikacjiModel> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Skrzynka odbiorcza (GET: /Wiadomosci/Odebrane)
    [HttpGet]
    public async Task<IActionResult> Odebrane()
    {
        var userId = _userManager.GetUserId(User);

        var wiadomosci = await _context.PrywatneWiadomosci
            .Include(w => w.Nadawca)
            .Where(w => w.OdbiorcaId == userId && !w.UsunietaPrzezOdbiorce)
            .OrderByDescending(w => w.DataWyslania)
            .ToListAsync();

        return View(wiadomosci);
    }

    // Skrzynka nadawcza (GET: /Wiadomosci/Wyslane)
    [HttpGet]
    public async Task<IActionResult> Wyslane()
    {
        var userId = _userManager.GetUserId(User);

        var wiadomosci = await _context.PrywatneWiadomosci
            .Include(w => w.Odbiorca)
            .Where(w => w.NadawcaId == userId && !w.UsunietaPrzezNadawce)
            .OrderByDescending(w => w.DataWyslania)
            .ToListAsync();

        return View(wiadomosci);
    }

    // Odczyt wiadomości z kontrolą dostępu (GET: /Wiadomosci/Szczegoly/5)
    [HttpGet]
    public async Task<IActionResult> Szczegoly(int id)
    {
        var userId = _userManager.GetUserId(User);

        var wiadomosc = await _context.PrywatneWiadomosci
            .Include(w => w.Nadawca)
            .Include(w => w.Odbiorca)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (wiadomosc == null)
        {
            return NotFound();
        }

        // Ograniczenie dostępu tylko do nadawcy i odbiorcy (którzy nie usunęli tej wiadomości)
        bool jestOdbiorca = wiadomosc.OdbiorcaId == userId && !wiadomosc.UsunietaPrzezOdbiorce;
        bool jestNadawca = wiadomosc.NadawcaId == userId && !wiadomosc.UsunietaPrzezNadawce;
        if (!jestOdbiorca && !jestNadawca)
        {
            return Forbid();
        }

        if (jestOdbiorca && !wiadomosc.CzyPrzeczytana)
        {
            wiadomosc.CzyPrzeczytana = true;
            await _context.SaveChangesAsync();
        }

        return View(wiadomosc);
    }

    // Formularz nowej wiadomości (GET: /Wiadomosci/Napisz)
    [HttpGet]
    public async Task<IActionResult> Napisz(string? odbiorcaId = null)
    {
        await ZaladujListeOdbiorcow(odbiorcaId);
        return View(new NowaWiadomoscViewModel { OdbiorcaId = odbiorcaId ?? "" });
    }

    // Wysłanie wiadomości (POST: /Wiadomosci/Napisz)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Napisz(NowaWiadomoscViewModel model)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            await ZaladujListeOdbiorcow(model.OdbiorcaId);
            return View(model);
        }

        var odbiorcaIstnieje = await _context.Users.AnyAsync(u => u.Id == model.OdbiorcaId);
        if (!odbiorcaIstnieje)
        {
            ModelState.AddModelError("OdbiorcaId", "Wybrany użytkownik nie istnieje.");
            await ZaladujListeOdbiorcow(model.OdbiorcaId);
            return View(model);
        }

        var wiadomosc = new PrywatnaWiadomoscModel
        {
            NadawcaId = userId,
            OdbiorcaId = model.OdbiorcaId,
            Temat = model.Temat,
            Tresc = model.Tresc,
            DataWyslania = DateTime.Now
        };

        _context.PrywatneWiadomosci.Add(wiadomosc);
        await _context.SaveChangesAsync();

        TempData["Komunikat"] = "Wiadomość została wysłana!";
        return RedirectToAction("Wyslane");
    }

    // Usunięcie wiadomości ze swojej skrzynki (POST: /Wiadomosci/Usun/5)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Usun(int id, string powrot = "Odebrane")
    {
        var userId = _userManager.GetUserId(User);

        var wiadomosc = await _context.PrywatneWiadomosci.FirstOrDefaultAsync(w => w.Id == id);
        if (wiadomosc == null)
        {
            return NotFound();
        }

        if (wiadomosc.OdbiorcaId != userId && wiadomosc.NadawcaId != userId)
        {
            return Forbid();
        }

        if (wiadomosc.OdbiorcaId == userId)
        {
            wiadomosc.UsunietaPrzezOdbiorce = true;
        }
        if (wiadomosc.NadawcaId == userId)
        {
            wiadomosc.UsunietaPrzezNadawce = true;
        }

        // Jeśli obie strony usunęły wiadomość ze swoich skrzynek, usuwamy rekord z bazy
        if (wiadomosc.UsunietaPrzezOdbiorce && wiadomosc.UsunietaPrzezNadawce)
        {
            _context.PrywatneWiadomosci.Remove(wiadomosc);
        }

        await _context.SaveChangesAsync();
        TempData["Komunikat"] = "Wiadomość została usunięta z Twojej skrzynki.";
        return RedirectToAction(powrot == "Wyslane" ? "Wyslane" : "Odebrane");
    }

    private async Task ZaladujListeOdbiorcow(string? wybranyId = null)
    {
        var aktualnyId = _userManager.GetUserId(User);
        var uzytkownicy = await _context.Users
            .Where(u => u.Id != aktualnyId)
            .OrderBy(u => u.UserName)
            .ToListAsync();

        ViewBag.Odbiorcy = new SelectList(uzytkownicy, "Id", "UserName", wybranyId);
    }
}
