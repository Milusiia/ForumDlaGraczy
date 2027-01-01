using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Authorization;

namespace ForumDlaGraczy.Controllers
{
    public class ModeratorzyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ModeratorzyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Przygotowanie list użytkowników i podforów
        private async Task PrzygotujListy()
        {
            ViewBag.Uzytkownicy = await _context.Users
                .OrderBy(u => u.UserName)
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = u.UserName
                })
                .ToListAsync();

            ViewBag.Podfora = await _context.Podfora
                .OrderBy(p => p.Nazwa)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Nazwa
                })
                .ToListAsync();
        }

        // Wyświetlenie listy moderatorów
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var przypisania = await _context.ModeratorzyPodforow
                .Include(p => p.Uzytkownik)
                .Include(p => p.Podforum)
                .ToListAsync();

            return View(przypisania);
        }

        // Formularz przypisywania moderatora
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Dodaj()
        {
            await PrzygotujListy();

            return View();
        }

        // Obsługa przypisywania moderatora
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Dodaj(PrzypisanieModeratoraModel model)
        {
            await PrzygotujListy();

            var uzytkownik = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == model.UzytkownikId);

            if (uzytkownik == null)
            {
                ModelState.AddModelError("UzytkownikId", "Nieprawidłowy użytkownik.");
            }

            var podforum = await _context.Podfora
                .FirstOrDefaultAsync(p => p.Id == model.PodforumId);

            if (podforum == null)
            {
                ModelState.AddModelError("PodforumId", "Nieprawidłowe podforum.");
            }

            bool istnieje = await _context.ModeratorzyPodforow
                .AnyAsync(p =>
                    p.UzytkownikId == model.UzytkownikId &&
                    p.PodforumId == model.PodforumId);

            if (istnieje)
            {
                ModelState.AddModelError("",
                    "Ten użytkownik jest już moderatorem tego podforum.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var przypisanie = new ModeratorPodforumModel
            {
                UzytkownikId = model.UzytkownikId,
                PodforumId = model.PodforumId ?? 0
            };

            _context.ModeratorzyPodforow.Add(przypisanie);

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Moderator został przypisany do podforum!";

            return RedirectToAction("Index");
        }

        // Formularz edycji przypisania moderatora
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Edytuj(int id)
        {
            var przypisanie = await _context.ModeratorzyPodforow
                .FindAsync(id);

            if (przypisanie == null)
            {
                return NotFound();
            }

            await PrzygotujListy();

            var model = new PrzypisanieModeratoraModel
            {
                UzytkownikId = przypisanie.UzytkownikId,
                PodforumId = przypisanie.PodforumId
            };
            ViewBag.Id = id;
            return View(model);
        }

        // Zapisanie zmian w przypisaniu moderatora
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edytuj(int id, PrzypisanieModeratoraModel model)
        {
            await PrzygotujListy();

            var przypisanie = await _context.ModeratorzyPodforow
                .FindAsync(id);

            if (przypisanie == null)
            {
                return NotFound();
            }

            var uzytkownik = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == model.UzytkownikId);

            if (uzytkownik == null)
            {
                ModelState.AddModelError("UzytkownikId", "Nieprawidłowy użytkownik.");
            }

            var podforum = await _context.Podfora
                .FirstOrDefaultAsync(p => p.Id == model.PodforumId);

            if (podforum == null)
            {
                ModelState.AddModelError("PodforumId", "Nieprawidłowe podforum.");
            }

            bool istnieje = await _context.ModeratorzyPodforow
                .AnyAsync(p =>
                    p.Id != id &&
                    p.UzytkownikId == model.UzytkownikId &&
                    p.PodforumId == model.PodforumId);

            if (istnieje)
            {
                ModelState.AddModelError("",
                    "Ten użytkownik jest już moderatorem tego podforum.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            przypisanie.UzytkownikId = model.UzytkownikId;
            przypisanie.PodforumId = model.PodforumId ?? 0;

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Przypisanie moderatora zostało zmienione!";

            return RedirectToAction("Index");
        }

        // Odebranie uprawnień moderatora
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Usun(int id)
        {
            var przypisanie = await _context.ModeratorzyPodforow
                .FindAsync(id);

            if (przypisanie != null)
            {
                _context.ModeratorzyPodforow.Remove(przypisanie);

                await _context.SaveChangesAsync();

                TempData["Komunikat"] = "Uprawnienia moderatora zostały odebrane!";
            }

            return RedirectToAction("Index");
        }
    }
}