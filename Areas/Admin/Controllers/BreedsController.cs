using DogBreedsApp.Services;
using DogBreedsApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogBreedsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class BreedsController : Controller
    {
        private readonly IDogBreedService _breedService;

        public BreedsController(IDogBreedService breedService)
        {
            _breedService = breedService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchString, int? breedGroupId)
        {
            ViewBag.CurrentSearch = searchString;
            ViewBag.CurrentGroup = breedGroupId;
            ViewBag.BreedGroups = await _breedService.GetBreedGroupSelectListAsync();

            var breeds = await _breedService.GetAllBreedsAsync(searchString, breedGroupId);
            return View(breeds);
        }

        [HttpGet]
        public async Task<IActionResult> Statistics()
        {
            var breeds = await _breedService.GetAllBreedsAsync();
            return View(breeds);
        }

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
            TempData["SuccessMessage"] = "Породата беше добавена успешно в каталога!";
            return RedirectToAction(nameof(Index));
        }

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
            return RedirectToAction(nameof(Index));
        }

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

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _breedService.DeleteBreedAsync(id);
            TempData["SuccessMessage"] = "Породата беше изтрита успешно!";
            return RedirectToAction(nameof(Index));
        }
    }
}