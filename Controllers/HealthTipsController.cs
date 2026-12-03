using DogBreedsApp.Models;
using DogBreedsApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DogBreedsApp.Controllers
{
    public class HealthTipsController : Controller
    {
        private readonly IHealthTipService _healthTipService;

        public HealthTipsController(IHealthTipService healthTipService)
        {
            _healthTipService = healthTipService;
        }
        public async Task<IActionResult> Index(string? category, int pageNumber = 1)
        {
            const int pageSize = 3;

            var tips = await _healthTipService.GetAllAsync(category);
            var categories = await _healthTipService.GetAllCategoriesAsync();

            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = category;

            var paginatedTips = PaginatedList<HealthTip>.CreateFromList(tips, pageNumber, pageSize);
            return View(paginatedTips);
        }
        public async Task<IActionResult> Details(int id)
        {
            var tip = await _healthTipService.GetByIdAsync(id);
            if (tip == null)
            {
                return NotFound();
            }

            return View(tip);
        }
    }
}
