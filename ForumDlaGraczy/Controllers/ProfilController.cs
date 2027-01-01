using ForumDlaGraczy.Models;
using ForumDlaGraczy.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ForumDlaGraczy.Controllers;

[Authorize]
public class ProfilController : Controller
{
    private readonly UserManager<UzytkownikAplikacjiModel> _userManager;

    public ProfilController(UserManager<UzytkownikAplikacjiModel> userManager)
    {
        _userManager = userManager;
    }

    // Wyświetlenie profilu (GET: /Profil)
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var uzytkownik = await _userManager.GetUserAsync(User);
        if (uzytkownik == null)
        {
            return NotFound();
        }

        return View(uzytkownik);
    }

    // Formularz edycji profilu (GET: /Profil/Edytuj)
    [HttpGet]
    public async Task<IActionResult> Edytuj()
    {
        var uzytkownik = await _userManager.GetUserAsync(User);
        if (uzytkownik == null)
        {
            return NotFound();
        }

        // Wypełniamy ViewModel aktualnymi danymi z bazy, żeby pokazały się w formularzu
        var model = new EdycjaProfiluViewModel
        {
            Email = uzytkownik.Email ?? "",
            WiadomosciNaStrone = uzytkownik.WiadomosciNaStrone,
            WybranaSkorka = uzytkownik.WybranaSkorka
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edytuj(EdycjaProfiluViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var uzytkownik = await _userManager.GetUserAsync(User);
        if (uzytkownik == null)
        {
            return NotFound();
        }

        // Przepisujemy zmienione dane z formularza do obiektu z bazy
        uzytkownik.Email = model.Email;
        uzytkownik.WiadomosciNaStrone = model.WiadomosciNaStrone;
        uzytkownik.WybranaSkorka = model.WybranaSkorka;

        var wynik = await _userManager.UpdateAsync(uzytkownik);     

        if (wynik.Succeeded)
        {
            Response.Cookies.Append("WybranaSkorka", model.WybranaSkorka, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddYears(1)
            });
            TempData["Komunikat"] = "Profil został zaktualizowany";
            return RedirectToAction("Index");
        }

        foreach (var blad in wynik.Errors)
        {
            ModelState.AddModelError(string.Empty, blad.Description);
        }

        return View(model);
    }
}