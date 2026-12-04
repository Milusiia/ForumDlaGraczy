using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Authorization;

namespace ForumDlaGraczy.Controllers
{
    public class PodforaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PodforaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Pobieranie kategorii z bazy
        private async Task PrzygotujKategorie()
        {
            var kategorie = await _context.Kategorie.ToListAsync();

            ViewBag.Kategorie = kategorie.Select(k => new SelectListItem
            {
                Value = k.Id.ToString(),
                Text = k.Nazwa
            }).ToList();
        }

        // Pobieranie nazw kategorii do listy podforów
        private async Task PrzygotujNazwyKategorii()
        {
            ViewBag.NazwyKategorii = await _context.Kategorie
                .ToDictionaryAsync(k => k.Id, k => k.Nazwa);
        }

        // Wyświetlenie listy podforów
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            await PrzygotujNazwyKategorii();

            var podfora = await _context.Podfora
                .Include(p => p.KategoriaForum)
                .ToListAsync();

            return View(podfora);
        }

        // Formularz dodawania podforum
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Dodaj()
        {
            await PrzygotujKategorie();

            return View();
        }

        // Obsługa dodawania podforum
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Dodaj(PodforumModel model)
        {
            await PrzygotujKategorie();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Podfora.Add(model);

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Podforum zostało dodane!";

            return RedirectToAction("Index");
        }

        // Formularz edycji podforum
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Edytuj(int id)
        {
            await PrzygotujKategorie();

            var podforum = await _context.Podfora.FindAsync(id);

            if (podforum == null)
            {
                return NotFound();
            }

            return View(podforum);
        }

        // Obsługa edycji podforum
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edytuj(PodforumModel model)
        {
            await PrzygotujKategorie();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var podforum = await _context.Podfora.FindAsync(model.Id);

            if (podforum == null)
            {
                return NotFound();
            }

            podforum.Nazwa = model.Nazwa;
            podforum.Opis = model.Opis;
            podforum.KategoriaForumId = model.KategoriaForumId;
            podforum.CzyAnonimowiMogaOgladac = model.CzyAnonimowiMogaOgladac;
            podforum.CzyAnonimowiMogaPisac = model.CzyAnonimowiMogaPisac;

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Podforum zostało zmienione!";

            return RedirectToAction("Index");
        }

        // Usuwanie podforum
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Usun(int id)
        {
            var podforum = await _context.Podfora.FindAsync(id);

            if (podforum != null)
            {
                bool maWatki = await _context.Topics
                    .AnyAsync(w => w.PodforumId == id);

                if (maWatki)
                {
                    TempData["Komunikat"] =
                        "Nie można usunąć podforum, ponieważ zawiera wątki!";
                }
                else
                {
                    _context.Podfora.Remove(podforum);

                    await _context.SaveChangesAsync();

                    TempData["Komunikat"] = "Podforum zostało usunięte!";
                }
            }

            return RedirectToAction("Index");
        }
    }
}