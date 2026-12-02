using DogBreedsApp.Data;
using DogBreedsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DogBreedsApp.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ApplicationDbContext _context;

        public FavoriteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ToggleFavoriteAsync(string userId, int dogBreedId)
        {
            var existing = await _context.FavoriteBreeds
                .FirstOrDefaultAsync(fb => fb.UserId == userId && fb.DogBreedId == dogBreedId);

            if (existing != null)
            {
                _context.FavoriteBreeds.Remove(existing);
                await _context.SaveChangesAsync();
                return false; 
            }

            var favorite = new FavoriteBreed
            {
                UserId = userId,
                DogBreedId = dogBreedId,
                AddedOn = DateTime.UtcNow
            };

            await _context.FavoriteBreeds.AddAsync(favorite);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsFavoriteAsync(string userId, int dogBreedId)
        {
            return await _context.FavoriteBreeds
                .AnyAsync(fb => fb.UserId == userId && fb.DogBreedId == dogBreedId);
        }

        public async Task<IEnumerable<DogBreed>> GetUserFavoriteBreedsAsync(string userId)
        {
            return await _context.FavoriteBreeds
                .Where(fb => fb.UserId == userId)
                .Include(fb => fb.DogBreed)
                    .ThenInclude(b => b.BreedGroup)
                .OrderByDescending(fb => fb.AddedOn)
                .Select(fb => fb.DogBreed)
                .ToListAsync();
        }

        public async Task<int> GetFavoritesCountForBreedAsync(int dogBreedId)
        {
            return await _context.FavoriteBreeds
                .CountAsync(fb => fb.DogBreedId == dogBreedId);
        }
    }
}
