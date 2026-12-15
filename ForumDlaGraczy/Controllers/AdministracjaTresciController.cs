using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Authorization;

namespace ForumDlaGraczy.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdministracjaTresciController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdministracjaTresciController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Wyświetlenie listy wszystkich wątków
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var watki = await _context.Topics
                .Include(w => w.Autor)
                .Include(w => w.Podforum)
                .Select(w => new WatekAdministracyjnyModel
                {
                    Id = w.Id,
                    Tytul = w.Tytul,
                    Autor = w.Autor != null ? w.Autor.UserName : "",
                    Podforum = w.Podforum != null ? w.Podforum.Nazwa : "",
                    DataUtworzenia = w.DataUtworzenia,
                    LiczbaOdslon = w.LiczbaOdslon,
                    CzyPrzypiety = w.CzyPrzypiety,
                    LiczbaOdpowiedzi = w.Posty.Count()
                })
                .OrderByDescending(w => w.CzyPrzypiety)
                .ThenByDescending(w => w.DataUtworzenia)
                .ToListAsync();

            return View(watki);
        }

        // Wyświetlenie odpowiedzi w wybranym wątku
        [HttpGet]
        public async Task<IActionResult> Wiadomosci(int id)
        {
            var watek = await _context.Topics
                .Include(w => w.Autor)
                .Include(w => w.Podforum)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (watek == null)
            {
                return NotFound();
            }

            ViewBag.Watek = new WatekAdministracyjnyModel
            {
                Id = watek.Id,
                Tytul = watek.Tytul,
                Autor = watek.Autor?.UserName ?? "",
                Podforum = watek.Podforum?.Nazwa ?? "",
                DataUtworzenia = watek.DataUtworzenia,
                LiczbaOdslon = watek.LiczbaOdslon,
                CzyPrzypiety = watek.CzyPrzypiety
            };

            var wiadomosci = await _context.Posts
                .Include(o => o.Autor)
                .Where(o => o.WatekId == id)
                .OrderBy(o => o.DataUtworzenia)
                .Select(o => new WiadomoscAdministracyjnaModel
                {
                    Id = o.Id,
                    WatekId = o.WatekId,
                    TytulWatku = watek.Tytul,
                    Autor = o.Autor != null ? o.Autor.UserName : "",
                    Tresc = o.Tresc,
                    DataUtworzenia = o.DataUtworzenia
                })
                .ToListAsync();

            return View(wiadomosci);
        }

        // Formularz edycji odpowiedzi
        [HttpGet]
        public async Task<IActionResult> EdytujWiadomosc(int id)
        {
            var wiadomosc = await _context.Posts
                .Include(o => o.Temat)
                .Include(o => o.Autor)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (wiadomosc == null)
            {
                return NotFound();
            }

            var model = new WiadomoscAdministracyjnaModel
            {
                Id = wiadomosc.Id,
                WatekId = wiadomosc.WatekId,
                TytulWatku = wiadomosc.Temat?.Tytul ?? "",
                Autor = wiadomosc.Autor?.UserName ?? "",
                Tresc = wiadomosc.Tresc,
                DataUtworzenia = wiadomosc.DataUtworzenia
            };

            return View(model);
        }

        // Obsługa edycji odpowiedzi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EdytujWiadomosc(
            WiadomoscAdministracyjnaModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var wiadomosc = await _context.Posts
                .FirstOrDefaultAsync(o => o.Id == model.Id);

            if (wiadomosc == null)
            {
                return NotFound();
            }

            wiadomosc.Tresc = model.Tresc;

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Wiadomość została zmieniona!";

            return RedirectToAction(
                "Wiadomosci",
                new { id = wiadomosc.WatekId });
        }

        // Usuwanie odpowiedzi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UsunWiadomosc(int id)
        {
            var wiadomosc = await _context.Posts
                .FirstOrDefaultAsync(o => o.Id == id);

            if (wiadomosc == null)
            {
                return NotFound();
            }

            int idWatku = wiadomosc.WatekId;

            _context.Posts.Remove(wiadomosc);

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Wiadomość została usunięta!";

            return RedirectToAction(
                "Wiadomosci",
                new { id = idWatku });
        }

        // Formularz edycji wątku
        [HttpGet]
        public async Task<IActionResult> EdytujWatek(int id)
        {
            var watek = await _context.Topics
                .FirstOrDefaultAsync(w => w.Id == id);

            if (watek == null)
            {
                return NotFound();
            }

            var pierwszaWiadomosc = await _context.Posts
                .Where(o => o.WatekId == id)
                .OrderBy(o => o.DataUtworzenia)
                .ThenBy(o => o.Id)
                .FirstOrDefaultAsync();

            if (pierwszaWiadomosc == null)
            {
                return NotFound();
            }

            ViewBag.Tresc = pierwszaWiadomosc.Tresc;

            return View(watek);
        }

        // Zapisanie zmian w wątku
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EdytujWatek(
            WatekModel model, string tresc)
        {
            var watek = await _context.Topics
                .FirstOrDefaultAsync(w => w.Id == model.Id);

            if (watek == null)
            {
                return NotFound();
            }

            var pierwszaWiadomosc = await _context.Posts
                .Where(o => o.WatekId == model.Id)
                .OrderBy(o => o.DataUtworzenia)
                .ThenBy(o => o.Id)
                .FirstOrDefaultAsync();

            if (pierwszaWiadomosc == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(model.Tytul) ||
                string.IsNullOrWhiteSpace(tresc))
            {
                ModelState.AddModelError("", "Tytuł i treść nie mogą być puste.");

                ViewBag.Tresc = tresc;
                return View(watek);
            }

            watek.Tytul = model.Tytul;
            pierwszaWiadomosc.Tresc = tresc;

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Wątek został zmieniony!";

            return RedirectToAction("Index");
        }
    }
}