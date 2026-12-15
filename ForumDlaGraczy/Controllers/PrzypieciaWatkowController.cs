using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Authorization;

namespace ForumDlaGraczy.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class PrzypieciaWatkowController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PrzypieciaWatkowController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Pobieranie wątków z bazy
        private async Task PrzygotujListeWatkow()
        {
            var watki = await _context.Topics.ToListAsync();

            ViewBag.Watki = watki.Select(w => new SelectListItem
            {
                Value = w.Id.ToString(),
                Text = w.Tytul
            }).ToList();
        }

        // Formularz przypinania wątku
        [HttpGet]
        public async Task<IActionResult> Edytuj()
        {
            await PrzygotujListeWatkow();

            return View();
        }

        // Obsługa formularza przypinania wątku
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edytuj(PrzypiecieWatkuModel model)
        {
            await PrzygotujListeWatkow();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var watek = await _context.Topics.FindAsync(model.WatekId);

            if (watek == null)
            {
                return NotFound();
            }

            watek.CzyPrzypiety = model.CzyPrzypiety;

            await _context.SaveChangesAsync();

            TempData["Komunikat"] = model.CzyPrzypiety
                ? "Wątek został przypięty!"
                : "Wątek został odpięty!";

            return RedirectToAction("Edytuj");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PrzelaczPrzypiecie(int id)
        {
            var watek = await _context.Topics.FindAsync(id);

            if (watek == null)
                return NotFound();

            watek.CzyPrzypiety = !watek.CzyPrzypiety;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "AdministracjaTresci");
        }
    }
}