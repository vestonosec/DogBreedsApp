using System.Security.Claims;
using DogBreedsApp.Services;
using DogBreedsApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogBreedsApp.Controllers
{
    public class DogBreedsController : Controller
    {
        private readonly IDogBreedService _breedService;
        private readonly IFavoriteService _favoriteService;
        private readonly IReviewService _reviewService;

        public DogBreedsController(
            IDogBreedService breedService,
            IFavoriteService favoriteService,
            IReviewService reviewService)
        {
            _breedService = breedService;
            _favoriteService = favoriteService;
            _reviewService = reviewService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(string? searchString, int? breedGroupId, int page = 1)
        {
            var model = await _breedService.GetPagedBreedsAsync(searchString, breedGroupId, page, pageSize: 3);
            return View(model);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var breed = await _breedService.GetBreedDetailsAsync(id);
            if (breed == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.CurrentUserId = userId;
            ViewBag.IsFavorite = userId != null && await _favoriteService.IsFavoriteAsync(userId, id);
            ViewBag.Reviews = await _reviewService.GetReviewsForBreedAsync(id);

            return View(breed);
        }

        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new DogBreedFormViewModel
            {
                BreedGroups = await _breedService.GetBreedGroupSelectListAsync(),
                CareRequirements = await _breedService.GetCareRequirementSelectListAsync()
            };
            return View(model);
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DogBreedFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.BreedGroups = await _breedService.GetBreedGroupSelectListAsync();
                model.CareRequirements = await _breedService.GetCareRequirementSelectListAsync();
                return View(model);
            }

            await _breedService.CreateBreedAsync(model);
            TempData["SuccessMessage"] = "Породата беше добавена успешно!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _breedService.GetBreedForEditAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            model.BreedGroups = await _breedService.GetBreedGroupSelectListAsync();
            model.CareRequirements = await _breedService.GetCareRequirementSelectListAsync();
            return View(model);
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DogBreedFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                model.BreedGroups = await _breedService.GetBreedGroupSelectListAsync();
                model.CareRequirements = await _breedService.GetCareRequirementSelectListAsync();
                return View(model);
            }

            await _breedService.UpdateBreedAsync(model);
            TempData["SuccessMessage"] = "Промените по породата бяха запазени!";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var breed = await _breedService.GetBreedDetailsAsync(id);
            if (breed == null)
            {
                return NotFound();
            }

            return View(breed);
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _breedService.DeleteBreedAsync(id);
            TempData["SuccessMessage"] = "Породата беше изтрита успешно!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int dogBreedId, int rating, string comment)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            if (string.IsNullOrWhiteSpace(comment))
            {
                TempData["ErrorMessage"] = "Коментарът не може да бъде празен.";
                return RedirectToAction(nameof(Details), new { id = dogBreedId });
            }

            await _reviewService.AddReviewAsync(userId, dogBreedId, rating, comment.Trim());
            TempData["SuccessMessage"] = "Вашият отзив беше публикуван!";
            return RedirectToAction(nameof(Details), new { id = dogBreedId });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(int reviewId, int dogBreedId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var deleted = await _reviewService.DeleteReviewAsync(reviewId, userId);
            if (deleted)
            {
                TempData["SuccessMessage"] = "Отзивът беше изтрит.";
            }
            else
            {
                TempData["ErrorMessage"] = "Нямате права да изтриете този отзив.";
            }

            return RedirectToAction(nameof(Details), new { id = dogBreedId });
        }
    }
}