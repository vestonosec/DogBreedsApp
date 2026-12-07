using DogBreedsApp.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DogBreedsApp.Services
{
    public interface IDogBreedService
    {
        Task<IEnumerable<DogBreedFormViewModel>> GetAllBreedsAsync(string? searchString = null, int? breedGroupId = null);
        Task<DogBreedPagedViewModel> GetPagedBreedsAsync(string? searchString = null, int? breedGroupId = null, int page = 1, int pageSize = 3);
        Task<DogBreedDetailsViewModel?> GetBreedDetailsAsync(int id);
        Task<DogBreedFormViewModel?> GetBreedForEditAsync(int id);
        Task CreateBreedAsync(DogBreedFormViewModel model);
        Task UpdateBreedAsync(DogBreedFormViewModel model);
        Task DeleteBreedAsync(int id);
        Task<IEnumerable<SelectListItem>> GetBreedGroupSelectListAsync();
        Task<IEnumerable<SelectListItem>> GetCareRequirementSelectListAsync();
    }
}