using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Authorization;

namespace ForumDlaGraczy.Controllers
{
    public class KategorieController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KategorieController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Wyświetlenie listy kategorii
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var kategorie = await _context.Kategorie.ToListAsync();

            return View(kategorie);
        }

        // Formularz dodawania kategorii
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public IActionResult Dodaj()
        {
            return View();
        }

        // Obsługa formularza dodawania kategorii
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Dodaj(KategoriaForumModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Kategorie.Add(model);

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Kategoria została dodana!";

            return RedirectToAction("Index");
        }

        // Formularz edycji kategorii
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Edytuj(int id)
        {
            var kategoria = await _context.Kategorie.FindAsync(id);

            if (kategoria == null)
            {
                return NotFound();
            }

            return View(kategoria);
        }

        // Obsługa formularza edycji kategorii
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edytuj(KategoriaForumModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var kategoria = await _context.Kategorie.FindAsync(model.Id);

            if (kategoria == null)
            {
                return NotFound();
            }

            kategoria.Nazwa = model.Nazwa;
            kategoria.Opis = model.Opis;

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Kategoria została zmieniona!";

            return RedirectToAction("Index");
        }

        // Usuwanie kategorii
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Usun(int id)
        {
            var kategoria = await _context.Kategorie.FindAsync(id);

            if (kategoria != null)
            {
                bool maPodfora = await _context.Podfora
                    .AnyAsync(p => p.KategoriaForumId == id);

                if (maPodfora)
                {
                    TempData["Komunikat"] =
                        "Nie można usunąć kategorii, ponieważ są do niej przypisane podfora!";
                }
                else
                {
                    _context.Kategorie.Remove(kategoria);

                    await _context.SaveChangesAsync();

                    TempData["Komunikat"] = "Kategoria została usunięta!";
                }
            }

            return RedirectToAction("Index");
        }
    }
}