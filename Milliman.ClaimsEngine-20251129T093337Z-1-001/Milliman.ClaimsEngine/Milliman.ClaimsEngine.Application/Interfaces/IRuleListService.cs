using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Interfaces
{
    public interface IRuleListService
    {
        Task<IEnumerable<RuleListMasterDTO>> GetAllAsync(CancellationToken ct = default);

        Task<RuleListMasterDTO?> GetByRuleCodeAsync(string ruleCode, CancellationToken ct = default);

        Task<IEnumerable<RuleListMasterDTO>> GetByCategoryAsync(string categoryCode, CancellationToken ct = default);

        Task<RuleListMaster> AddAsync(RuleListMasterDTO dto, CancellationToken ct = default);

        Task<RuleListMaster?> UpdateAsync(string ruleCode, RuleListMasterDTO dto, CancellationToken ct = default);

        Task<bool> DeleteAsync(string ruleCode, CancellationToken ct = default);

        Task<bool> ExistsByRuleCodeAsync(string categoryCode, string ruleCode, CancellationToken ct = default);
    }
}
  