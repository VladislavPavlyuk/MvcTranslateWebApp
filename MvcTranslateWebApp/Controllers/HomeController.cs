using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcTranslateWebApp.Models;
using MvcTranslateWebApp.Services;

namespace MvcTranslateWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly TranslateService _translateService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IConfiguration configuration, ILogger<HomeController> logger)
        {
            _translateService = new TranslateService(
                configuration["TranslateService:SubscriptionKey"],
                configuration["TranslateService:Endpoint"],
                configuration["TranslateService:Region"]);

            _logger = logger;
        }

        // GET /
        [HttpGet]
        public IActionResult Index()
        {
            return View(new TranslateViewModel());
        }

        // POST /
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(TranslateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _translateService.TranslateAsync(
                    text:           model.InputText,
                    targetLanguage: model.TargetLanguageCode,
                    // Pass "auto" when source is left blank so Azure detects it
                    sourceLanguage: string.IsNullOrWhiteSpace(model.SourceLanguageCode)
                                    ? null
                                    : model.SourceLanguageCode);

                model.TranslatedText   = result.TranslatedText;
                model.DetectedLanguage = result.DetectedLanguage;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Translation failed for target={Target}", model.TargetLanguageCode);
                model.ErrorMessage = $"Translation failed: {ex.Message}";
            }

            return View(model);
        }

        // GET /Home/Privacy
        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
