using Microsoft.AspNetCore.Mvc.Rendering;

namespace DogBreedsApp.ViewModels
{
    public class DogBreedPagedViewModel
    {
        public IEnumerable<DogBreedFormViewModel> Breeds { get; set; } = new List<DogBreedFormViewModel>();
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int TotalCount { get; set; }
        public string? SearchString { get; set; }
        public int? BreedGroupId { get; set; }
        public IEnumerable<SelectListItem> BreedGroups { get; set; } = new List<SelectListItem>();

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}