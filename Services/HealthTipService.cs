using DogBreedsApp.Data;
using DogBreedsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DogBreedsApp.Services
{
    public class HealthTipService : IHealthTipService
    {
        private readonly ApplicationDbContext _context;

        public HealthTipService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<HealthTip>> GetAllAsync(string? category = null)
        {
            var query = _context.HealthTips
                .Include(h => h.DogBreed)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(h => h.Category == category);
            }

            return await query
                .OrderByDescending(h => h.PublishedOn)
                .ToListAsync();
        }

        public async Task<HealthTip?> GetByIdAsync(int id)
        {
            return await _context.HealthTips
                .Include(h => h.DogBreed)
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task<IEnumerable<string>> GetAllCategoriesAsync()
        {
            return await _context.HealthTips
                .Select(h => h.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task CreateAsync(HealthTip healthTip)
        {
            healthTip.PublishedOn = DateTime.UtcNow;
            await _context.HealthTips.AddAsync(healthTip);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(HealthTip healthTip)
        {
            _context.HealthTips.Update(healthTip);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tip = await _context.HealthTips.FindAsync(id);
            if (tip == null)
            {
                return false;
            }

            _context.HealthTips.Remove(tip);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
