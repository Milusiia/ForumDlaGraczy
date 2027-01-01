using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForumDlaGraczy.Controllers
{
    public class ZgloszeniaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<UzytkownikAplikacjiModel> _userManager;

        public ZgloszeniaController(
            ApplicationDbContext context,
            UserManager<UzytkownikAplikacjiModel> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Wyświetlenie zgłoszeń - tylko administrator
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var zgloszenia = await _context.Zgloszenia
                 .Include(z => z.Zglaszajacy)
                 .Include(z => z.Odpowiedz)
                     .ThenInclude(o => o!.Autor)
                 .Include(z => z.Odpowiedz)
                     .ThenInclude(o => o!.Temat)
                 .ToListAsync();

            return View(zgloszenia);
        }

        // Dodanie nowego zgłoszenia - zalogowany użytkownik
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Dodaj(int odpowiedzId)
        {
            var odpowiedz = await _context.Posts
                .FirstOrDefaultAsync(o => o.Id == odpowiedzId);

            if (odpowiedz == null)
            {
                return NotFound();
            }

            var model = new ZgloszenieModel
            {
                OdpowiedzId = odpowiedzId
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Dodaj(ZgloszenieModel model)
        {
            ModelState.Remove(nameof(model.ZglaszajacyId));
            ModelState.Remove(nameof(model.Zglaszajacy));

            var odpowiedz = await _context.Posts
                .FirstOrDefaultAsync(o => o.Id == model.OdpowiedzId);

            if (odpowiedz == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var uzytkownik = await _userManager.GetUserAsync(User);

            if (uzytkownik == null)
            {
                return Challenge();
            }

            var zgloszenie = new ZgloszenieModel
            {
                OdpowiedzId = model.OdpowiedzId,
                ZglaszajacyId = uzytkownik.Id,
                Powod = model.Powod,
                Status = "Oczekujące",
                DataZgloszenia = DateTime.Now
            };

            _context.Zgloszenia.Add(zgloszenie);
            await _context.SaveChangesAsync();

            TempData["Komunikat"] = "Zgłoszenie zostało wysłane.";

            return RedirectToAction("Index", "Home");
        }

        // Oznaczenie zgłoszenia jako rozpatrzone - tylko administrator
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rozpatrz(int id)
        {
            var zgloszenie = await _context.Zgloszenia
                .FirstOrDefaultAsync(z => z.Id == id);

            if (zgloszenie != null)
            {
                zgloszenie.Status = "Rozpatrzone";
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}