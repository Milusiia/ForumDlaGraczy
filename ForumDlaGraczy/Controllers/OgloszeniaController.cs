using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Authorization;

namespace ForumDlaGraczy.Controllers
{
    public class OgloszeniaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OgloszeniaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Wyświetlenie listy ogłoszeń
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var ogloszenia = await _context.Ogloszenia.ToListAsync();

            return View(ogloszenia);
        }

        // Formularz dodawania ogłoszenia
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public IActionResult Dodaj()
        {
            return View();
        }

        // Dodawanie ogłoszenia
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Dodaj(OgloszenieModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Ogloszenia.Add(model);
            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Ogłoszenie zostało dodane!";

            return RedirectToAction("Index");
        }

        // Formularz edycji ogłoszenia
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Edytuj(int id)
        {
            var ogloszenie = await _context.Ogloszenia.FindAsync(id);

            if (ogloszenie == null)
            {
                return NotFound();
            }

            return View(ogloszenie);
        }

        // Edycja ogłoszenia
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edytuj(OgloszenieModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ogloszenie = await _context.Ogloszenia.FindAsync(model.Id);

            if (ogloszenie == null)
            {
                return NotFound();
            }

            ogloszenie.Tytul = model.Tytul;
            ogloszenie.Tresc = model.Tresc;

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Ogłoszenie zostało zmienione!";

            return RedirectToAction("Index");
        }

        // Usuwanie ogłoszenia
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Usun(int id)
        {
            var ogloszenie = await _context.Ogloszenia.FindAsync(id);

            if (ogloszenie != null)
            {
                _context.Ogloszenia.Remove(ogloszenie);
                await _context.SaveChangesAsync();

                TempData["Komunikat"] = "Ogłoszenie zostało usunięte!";
            }

            return RedirectToAction("Index");
        }
    }
}