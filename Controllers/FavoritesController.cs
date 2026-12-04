using DogBreedsApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DogBreedsApp.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        // GET: /Favorites
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var favorites = await _favoriteService.GetUserFavoritesAsync(userId);
            return View(favorites);
        }

        // POST: /Favorites/Toggle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int dogBreedId, string? returnUrl = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var isNowFavorite = await _favoriteService.ToggleFavoriteAsync(userId, dogBreedId);

            TempData["SuccessMessage"] = isNowFavorite
                ? "Породата беше добавена в любими!"
                : "Породата беше премахната от любими.";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Details", "DogBreeds", new { id = dogBreedId });
        }
    }
}
