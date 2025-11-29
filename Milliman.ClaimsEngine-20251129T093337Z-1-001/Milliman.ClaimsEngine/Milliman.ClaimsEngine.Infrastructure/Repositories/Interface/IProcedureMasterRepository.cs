using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Interface
{
    public interface IProcedureMasterRepository
    {
        Task<IEnumerable<ProcedureMaster>> GetAllAsync(CancellationToken ct = default);
        Task<ProcedureMaster?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ProcedureMaster> AddAsync(ProcedureMaster entity, CancellationToken ct = default);
        Task<ProcedureMaster?> UpdateAsync(ProcedureMaster entity, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsAsync(string primaryCode, CancellationToken ct = default);
    }
}
