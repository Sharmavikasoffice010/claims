using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Interfaces
{
    public interface IDiagnosisMasterService
    {
        Task<IEnumerable<DiagnosisMasterDTO>> GetAllAsync(CancellationToken ct = default);
        Task<DiagnosisMasterDTO?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<DiagnosisMasterDTO> AddAsync(DiagnosisMasterDTO dto, CancellationToken ct = default);
        Task<DiagnosisMasterDTO?> UpdateAsync(int id, DiagnosisMasterDTO dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }

}
