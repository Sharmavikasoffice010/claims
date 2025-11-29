using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Interfaces
{
    public interface IClaimsRefService
    {
        Task<Category> AddAsync(CategoryDTO entity, CancellationToken ct = default);
        Task<IEnumerable<CategoryDTO>> GetAllAsync(CancellationToken ct = default);
        Task<bool> ExistsByCategoryCodeAsync(string categoryCode, CancellationToken ct = default);

        Task<bool> DeleteAsync(string categoryCode);
        Task<CategoryDTO?> GetByIdAsync(string categoryCode, CancellationToken ct = default);


        Task<Category> UpdateAsync(string categoryCode, CategoryDTO categoryDTO);

    }
}
