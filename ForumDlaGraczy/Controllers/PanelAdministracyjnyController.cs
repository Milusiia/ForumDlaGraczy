using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ForumDlaGraczy.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class PanelAdministracyjnyController : Controller
    {
        // Wyświetlenie strony głównej panelu
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}