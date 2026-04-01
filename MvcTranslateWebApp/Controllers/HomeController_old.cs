using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcTranslateWebApp.Models;
using MvcTranslateWebApp.Services;

namespace _MvcTranslateWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly TranslateService _translateService;

        public HomeController(IConfiguration configuration)
        {
            _translateService = new Services.TranslateService(
                configuration["TranslateService:SubscriptionKey"],
                configuration["TranslateService:Endpoint"],
                configuration["TranslateService:Region"]);
        }

        public IActionResult Index()
        {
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
}
