using GamificationPlatform.Models;

namespace GamificationPlatform.DAL
{
    // Defines the database operations for the shared default images.
    public interface IDefaultImageRepository
    {
        // Returns all default images.
        Task<List<DefaultImage>> GetAllAsync();

        // Returns a default image by its id.
        Task<DefaultImage?> GetByIdAsync(int id);

        // Returns the Question 1 image, found by name or by its bundled file path.
        Task<DefaultImage?> GetFallbackAsync();

        // Returns true when a default image has this address.
        Task<bool> ExistsWithUrlAsync(string imageUrl);

        // Adds a new default image.
        Task AddAsync(DefaultImage image);

        // Saves changes to an existing default image.
        Task UpdateAsync(DefaultImage image);

        // Deletes a default image.
        Task DeleteAsync(DefaultImage image);
    }
}
