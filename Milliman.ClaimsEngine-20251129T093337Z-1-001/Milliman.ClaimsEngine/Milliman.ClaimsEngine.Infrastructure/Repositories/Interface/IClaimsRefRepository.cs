using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Interface
{
    public interface IClaimsRefRepository
    {
        Task<Category> AddAsync(Category entity, CancellationToken ct = default);
        Task<IEnumerable<Category>> GetAllAsync(CancellationToken ct = default);
        Task<bool> ExistsByCategoryCodeAsync(string categoryCode, CancellationToken ct = default);

        Task<bool> DeleteAsync(string categoryCode);
        Task<Category?> GetByIdAsync(string categoryCode, CancellationToken ct = default);
        Task<Category> UpdateAsync(string categoryCode, Category entity);
    }
}
