using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ForumDlaGraczy.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class RangiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RangiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Pobieranie użytkowników i rang z bazy
        private async Task PrzygotujListy()
        {
            var uzytkownicy = await _context.Users.ToListAsync();

            ViewBag.Uzytkownicy = uzytkownicy.Select(u => new SelectListItem
            {
                Value = u.Id,
                Text = u.UserName ?? "Bez nazwy"
            }).ToList();

            var rangi = await _context.Rangi.ToListAsync();

            ViewBag.Rangi = rangi.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Nazwa
            }).ToList();
        }

        // Formularz zmiany rangi
        [HttpGet]
        public async Task<IActionResult> Edytuj()
        {
            await PrzygotujListy();

            return View();
        }

        // Obsługa formularza zmiany rangi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edytuj(ZmianaRangiModel model)
        {
            await PrzygotujListy();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var uzytkownik = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == model.UzytkownikId);

            if (uzytkownik == null)
            {
                return NotFound();
            }

            var ranga = await _context.Rangi
                .FirstOrDefaultAsync(r => r.Id == model.Ranga.Value);

            if (ranga == null)
            {
                ModelState.AddModelError("Ranga", "Wybrana ranga nie istnieje.");
                return View(model);
            }

            uzytkownik.RangaId = ranga.Id;

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Ranga użytkownika została zmieniona!";

            return RedirectToAction("Edytuj");
        }
    }
}