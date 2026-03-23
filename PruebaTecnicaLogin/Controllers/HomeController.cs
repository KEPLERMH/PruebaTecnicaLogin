using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaLogin.Models;
using System.Diagnostics;

namespace PruebaTecnicaLogin.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult perfil()
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (usuario == null)
            {
                TempData["Mensaje"] = "Sesión expirada";
                return RedirectToAction("Index", "Login");
            }
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
