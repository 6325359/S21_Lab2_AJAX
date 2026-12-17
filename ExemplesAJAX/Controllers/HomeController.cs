using ExemplesAJAX.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Diagnostics;

namespace ExemplesAJAX.Controllers
{
    
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        // =====================================================================
        // S21 Labo 2 - PARTIE 1 : Action retournant la vue partielle simple
        // Retourne Views/Home/Partielle.cshtml sans le _Layout (juste le fragment HTML)
        // L'action porte le même nom que la vue, donc PartialView() la trouve automatiquement
        // =====================================================================
        public IActionResult Partielle()
        {
            return PartialView();
        }

        // =====================================================================
        // S21 Labo 2 - PARTIE 2 : Action recevant des données via AJAX $.get
        // ASP.NET Core remplit automatiquement le paramètre dto avec les valeurs
        // de l'URL (?qty=...&texte=...) (la liaison ne tient pas compte des majuscules)
        // =====================================================================
        public IActionResult Partielle2(Partielle2DTO dto)
        {
            // Retourne la vue Views/Home/Partielle2.cshtml avec l'objet dto comme modèle
            return PartialView("Partielle2", dto);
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
}
