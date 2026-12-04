using DogBreedsApp.Data;
using DogBreedsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DogBreedsApp.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _context;

        public ReviewService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Review>> GetReviewsForBreedAsync(int dogBreedId)
        {
            return await _context.Reviews
                .Where(r => r.DogBreedId == dogBreedId)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task AddReviewAsync(string userId, int dogBreedId, int rating, string comment)
        {
            var review = new Review
            {
                UserId = userId,
                DogBreedId = dogBreedId,
                Rating = Math.Clamp(rating, 1, 5),
                Comment = comment,
                CreatedOn = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteReviewAsync(int reviewId, string userId)
        {
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == userId);

            if (review == null)
            {
                return false;
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}