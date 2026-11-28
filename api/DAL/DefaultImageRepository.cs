using GamificationPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace GamificationPlatform.DAL
{
    // Handles database operations related to the shared default images.
    // The context is shared with the other repositories in the same request,
    // so changes made through them are saved together with these operations.
    public class DefaultImageRepository : IDefaultImageRepository
    {
        private const string FallbackName = "Question 1";
        private const string FallbackUrl = "/images/Question_1.png";

        private readonly ChallengeDbContext _context;
        private readonly ILogger<DefaultImageRepository> _logger;

        public DefaultImageRepository(
            ChallengeDbContext context,
            ILogger<DefaultImageRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Returns all default images.
        public async Task<List<DefaultImage>> GetAllAsync()
        {
            try
            {
                return await _context.DefaultImages.ToListAsync();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogFailure(ex, nameof(GetAllAsync));
                throw;
            }
        }

        // Returns a default image by its id.
        public async Task<DefaultImage?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.DefaultImages.FindAsync(id);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogFailure(ex, nameof(GetByIdAsync));
                throw;
            }
        }

        // Prefers the image named Question 1, so a renamed copy of the bundled file
        // is only used when no image has that name.
        public async Task<DefaultImage?> GetFallbackAsync()
        {
            try
            {
                return await _context.DefaultImages
                    .Where(image => image.Name == FallbackName ||
                                    image.ImageUrl == FallbackUrl)
                    .OrderByDescending(image => image.Name == FallbackName)
                    .ThenBy(image => image.DefaultImageId)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogFailure(ex, nameof(GetFallbackAsync));
                throw;
            }
        }

        // Returns true when a default image has this address.
        public async Task<bool> ExistsWithUrlAsync(string imageUrl)
        {
            try
            {
                return await _context.DefaultImages
                    .AnyAsync(image => image.ImageUrl == imageUrl);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogFailure(ex, nameof(ExistsWithUrlAsync));
                throw;
            }
        }

        // Adds a new default image.
        public async Task AddAsync(DefaultImage image)
        {
            try
            {
                _context.DefaultImages.Add(image);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogFailure(ex, nameof(AddAsync));
                throw;
            }
        }

        // Saves changes to an existing default image.
        public async Task UpdateAsync(DefaultImage image)
        {
            try
            {
                _context.DefaultImages.Update(image);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogFailure(ex, nameof(UpdateAsync));
                throw;
            }
        }

        // Deletes a default image.
        public async Task DeleteAsync(DefaultImage image)
        {
            try
            {
                _context.DefaultImages.Remove(image);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogFailure(ex, nameof(DeleteAsync));
                throw;
            }
        }

        private void LogFailure(Exception ex, string operation)
        {
            _logger.LogError(
                ex,
                "Database operation {Operation} failed in {Repository}.",
                operation,
                nameof(DefaultImageRepository));
        }
    }
}
