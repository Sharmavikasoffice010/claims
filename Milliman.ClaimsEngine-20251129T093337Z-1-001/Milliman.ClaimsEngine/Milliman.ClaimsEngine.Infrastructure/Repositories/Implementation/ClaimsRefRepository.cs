using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation
{
    public class ClaimsRefRepository : IClaimsRefRepository
    {
        private readonly ClaimsDbContext _dbContext;
        private readonly ILogger<ClaimsRefRepository> _logger;

        public ClaimsRefRepository(ClaimsDbContext dbContext,ILogger<ClaimsRefRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<Category> AddAsync(Category entity, CancellationToken ct = default)
        {
            await _dbContext.Categories.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<bool> DeleteAsync(string categoryCode)
        {
            var category = await _dbContext.Categories.FindAsync(categoryCode);

            if (category == null)
                return false;

            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByCategoryCodeAsync(string categoryCode, CancellationToken ct = default)
        {
            return await _dbContext.Categories
                .AnyAsync(c => c.CategoryCode == categoryCode, ct);
        }

        public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Categories
                .AsNoTracking()
                .ToListAsync(ct);
        }
        public async Task<Category?> GetByIdAsync(string categoryCode, CancellationToken ct = default)
        {
            return await _dbContext.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryCode == categoryCode, ct);
        }


        public async Task<Category> UpdateAsync(string categoryCode, Category entity)
        {
            var category = await _dbContext.Categories.FindAsync(categoryCode);
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            if (category == null)
                return null!;

         
            category.CategoryCode = entity.CategoryCode;
            category.CategoryName = entity.CategoryName;
            category.Description = entity.Description;
            category.IsActive = entity.IsActive;
            // category.UpdatedOn = DateTime.UtcNow;
            
            category.UpdatedOn = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
          
            _dbContext.Categories.Update(category);
            await _dbContext.SaveChangesAsync();

            return category;
        }

    }
}
