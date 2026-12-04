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

        public async Task<IEnumerable<DogBreed>> GetUserFavoritesAsync(string userId)
        {
            return await _context.FavoriteBreeds
                .Where(f => f.UserId == userId)
                .Include(f => f.DogBreed)
                    .ThenInclude(b => b!.BreedGroup)
                .Select(f => f.DogBreed!)
                .ToListAsync();
        }

        public async Task<bool> IsFavoriteAsync(string userId, int dogBreedId)
        {
            return await _context.FavoriteBreeds
                .AnyAsync(f => f.UserId == userId && f.DogBreedId == dogBreedId);
        }

        public async Task<bool> ToggleFavoriteAsync(string userId, int dogBreedId)
        {
            var existing = await _context.FavoriteBreeds
                .FirstOrDefaultAsync(f => f.UserId == userId && f.DogBreedId == dogBreedId);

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

            _context.FavoriteBreeds.Add(favorite);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
