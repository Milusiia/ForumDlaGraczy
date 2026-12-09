using System.Diagnostics;
using ForumDlaGraczy.Data;
using ForumDlaGraczy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForumDlaGraczy.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Kategorie = await _context.Kategorie.ToListAsync();
        ViewBag.Podfora = await _context.Podfora.ToListAsync();
        ViewBag.OstatnieWatki = await _context.Topics
            .Include(w => w.Autor)
            .OrderByDescending(w => w.DataUtworzenia)
            .Take(5)
            .ToListAsync();

        ViewBag.LiczbaUzytkownikow = await _context.Users.CountAsync();
        ViewBag.LiczbaWatkow = await _context.Topics.CountAsync();
        ViewBag.LiczbaPostow = await _context.Posts.CountAsync();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
