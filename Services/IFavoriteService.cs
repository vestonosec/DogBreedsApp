using DogBreedsApp.Models;

namespace DogBreedsApp.Services
{
    public interface IFavoriteService
    {
        Task<IEnumerable<DogBreed>> GetUserFavoritesAsync(string userId);
        Task<bool> IsFavoriteAsync(string userId, int dogBreedId);
        Task<bool> ToggleFavoriteAsync(string userId, int dogBreedId);
    }
}