using ForumDlaGraczy.Models;
using ForumDlaGraczy.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ForumDlaGraczy.Controllers;

public class KontoController : Controller
{
    private readonly UserManager<UzytkownikAplikacjiModel> _userManager;
    private readonly SignInManager<UzytkownikAplikacjiModel> _signInManager;

    public KontoController(
        UserManager<UzytkownikAplikacjiModel> userManager,
        SignInManager<UzytkownikAplikacjiModel> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // pusty formularz rejestracji
    [HttpGet]
    public IActionResult Rejestracja()
    {
        return View();
    }

    // odbieranie danych z formularza (POST: /Konto/Rejestracja)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rejestracja(RejestracjaViewModel model)
    {
        if (!ModelState.IsValid)
            {
                return View(model);
            }

        var uzytkownik = new UzytkownikAplikacjiModel
        {
            UserName = model.NazwaUzytkownika,
            Email = model.Email
        };

        // Zapisujemy użytkownika w bazie wraz z zahaszowanym hasłem
        var wynik = await _userManager.CreateAsync(uzytkownik, model.Haslo);

        if (wynik.Succeeded)
        {
            // Udana rejestracja -> od razu logujemy użytkownika
            await _signInManager.SignInAsync(uzytkownik, isPersistent: false);

            return RedirectToAction("Index", "Home");
        }

        // Jeśli CreateAsync się nie udało (np. zajęty login lub za słabe hasło),
        // przepisujemy błędy z Identity do ModelState, żeby wyświetliły się w formularzu:
        foreach (var blad in wynik.Errors)
        {
            ModelState.AddModelError(string.Empty, blad.Description);
        }

        return View(model);
    }
    
    // Wyświetlenie formularza logowania (GET: /Konto/Logowanie)
    [HttpGet]
    public IActionResult Logowanie()
    {
        return View();
    }

    // Obsługa logowania (POST: /Konto/Logowanie)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logowanie(LogowanieViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var wynik = await _signInManager.PasswordSignInAsync(model.NazwaUzytkownika, model.Haslo, model.ZapamietajMnie, lockoutOnFailure: false);

        if (wynik.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Nieprawidłowa nazwa użytkownika lub hasło.");
        return View(model);
    }

    // Wylogowanie (POST: /Konto/Wyloguj)
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Wyloguj()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult BrakDostepu()
    {
        return View();
    }
}