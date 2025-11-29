using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Interfaces
{
     public  interface IProcedureMasterService
    {
        Task<ProcedureMasterDTO> AddAsync(ProcedureMasterDTO dto, CancellationToken ct=default);
        Task<IEnumerable<ProcedureMasterDTO>> GetAllAsync(CancellationToken ct = default);
        Task<ProcedureMasterDTO?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<ProcedureMasterDTO?> UpdateAsync(int id, ProcedureMasterDTO dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
