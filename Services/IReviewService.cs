using DogBreedsApp.Models;

namespace DogBreedsApp.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetReviewsByBreedIdAsync(int dogBreedId);
        Task AddReviewAsync(int dogBreedId, string userId, string comment, int rating);
        Task<bool> DeleteReviewAsync(int reviewId, string userId, bool isAdmin);
        Task<double> GetAverageRatingAsync(int dogBreedId);
    }
}