using DogBreedsApp.Models;

namespace DogBreedsApp.Services
{
    public interface IHealthTipService
    {
        Task<IEnumerable<HealthTip>> GetAllAsync(string? category = null);
        Task<HealthTip?> GetByIdAsync(int id);
        Task<IEnumerable<string>> GetAllCategoriesAsync();
        Task CreateAsync(HealthTip healthTip);
        Task UpdateAsync(HealthTip healthTip);
        Task<bool> DeleteAsync(int id);
    }
} 