using Microsoft.AspNetCore.Mvc;
using todos1tp.Services;

namespace todos1tp.Controllers
{
    public class ThemeController : Controller
    {
        private readonly IThemeService _themeService;

        public ThemeController(IThemeService themeService)
        {
            _themeService = themeService;
        }

        public IActionResult Switch()
        {
            _themeService.ToggleTheme(HttpContext);
            return RedirectToAction("Index", "Home");
        }
    }
}