using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Interface
{
    public interface IRuleListRepository
    {
        Task<IEnumerable<RuleListMaster>> GetAllAsync(CancellationToken ct = default);

        Task<RuleListMaster?> GetByRuleCodeAsync(string ruleCode, CancellationToken ct = default);

        Task<IEnumerable<RuleListMaster>> GetByCategoryCodeAsync(string categoryCode, CancellationToken ct = default);

        Task<RuleListMaster> AddAsync(RuleListMaster entity, CancellationToken ct = default);

        Task<RuleListMaster?> UpdateAsync(string ruleCode, RuleListMaster entity, CancellationToken ct = default);

        Task<bool> DeleteAsync(string ruleCode, CancellationToken ct = default);

        Task<bool> ExistsByRuleCodeAsync(string categoryCode, string ruleCode, CancellationToken ct = default);
    }
}
