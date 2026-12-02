using DogBreedsApp.Models;

namespace DogBreedsApp.Services
{
    public interface IFavoriteService
    {
        Task<bool> ToggleFavoriteAsync(string userId, int dogBreedId);
        Task<bool> IsFavoriteAsync(string userId, int dogBreedId);
        Task<IEnumerable<DogBreed>> GetUserFavoriteBreedsAsync(string userId);
        Task<int> GetFavoritesCountForBreedAsync(int dogBreedId);
    }
}