using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Interfaces
{
    public interface INcciRuleService
    {
        Task<NcciRuleDTO> AddRuleAsync(NcciRuleDTO dto, CancellationToken ct = default);
        Task<NcciRuleDTO?> GetRuleAsync(string ruleId, CancellationToken ct = default);
        Task<IEnumerable<NcciRuleDTO>> GetAllAsync(CancellationToken ct = default);
        Task<NcciRuleDTO?> UpdateAsync(string ruleId, NcciRuleDTO dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(string ruleId, CancellationToken ct = default);
    }
}
