using System.Text.Encodings.Web;
using DogBreedsApp.Data;
using DogBreedsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DogBreedsApp.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _context;
        private readonly HtmlEncoder _htmlEncoder;

        public ReviewService(ApplicationDbContext context, HtmlEncoder htmlEncoder)
        {
            _context = context;
            _htmlEncoder = htmlEncoder;
        }

        public async Task<IEnumerable<Review>> GetReviewsByBreedIdAsync(int dogBreedId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Where(r => r.DogBreedId == dogBreedId)
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task AddReviewAsync(int dogBreedId, string userId, string comment, int rating)
        {
            var sanitizedComment = _htmlEncoder.Encode(comment.Trim());

            var review = new Review
            {
                DogBreedId = dogBreedId,
                UserId = userId,
                Comment = sanitizedComment,
                Rating = Math.Clamp(rating, 1, 5),
                CreatedOn = DateTime.UtcNow
            };

            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteReviewAsync(int reviewId, string userId, bool isAdmin)
        {
            var review = await _context.Reviews.FindAsync(reviewId);
            if (review == null)
            {
                return false;
            }

            if (review.UserId != userId && !isAdmin)
            {
                return false;
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<double> GetAverageRatingAsync(int dogBreedId)
        {
            var ratings = await _context.Reviews
                .Where(r => r.DogBreedId == dogBreedId)
                .Select(r => r.Rating)
                .ToListAsync();

            return ratings.Any() ? Math.Round(ratings.Average(), 1) : 0.0;
        }
    }
}