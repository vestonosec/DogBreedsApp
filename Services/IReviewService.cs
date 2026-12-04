using DogBreedsApp.Models;

namespace DogBreedsApp.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetReviewsForBreedAsync(int dogBreedId);
        Task AddReviewAsync(string userId, int dogBreedId, int rating, string comment);
        Task<bool> DeleteReviewAsync(int reviewId, string userId);
    }
}