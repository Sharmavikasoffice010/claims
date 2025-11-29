using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Interface
{
    public interface IDiagnosisMasterRepository
    {
        Task<IEnumerable<DiagnosisMaster>> GetAllAsync(CancellationToken ct = default);
        Task<DiagnosisMaster?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsAsync(string secondaryCode, CancellationToken ct = default);
        Task<DiagnosisMaster> AddAsync(DiagnosisMaster entity, CancellationToken ct = default);
        Task<DiagnosisMaster?> UpdateAsync(DiagnosisMaster entity, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
