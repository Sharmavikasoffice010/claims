// Milliman.ClaimsEngine.Infrastructure.Repositories.Interface/INcciRuleRepository.cs
using Milliman.ClaimsEngine.Core.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Interface
{
    public interface INcciRuleRepository
    {
        Task<NcciRuleEntity> AddAsync(NcciRuleEntity entity, CancellationToken ct = default);
        Task<NcciRuleEntity?> GetByRuleIdAsync(string ruleId, CancellationToken ct = default);
        Task<IEnumerable<NcciRuleEntity>> GetAllAsync(CancellationToken ct = default);
        Task<bool> ExistsByRuleIdAsync(string ruleId, CancellationToken ct = default);
        Task<bool> DeleteAsync(string ruleId, CancellationToken ct = default);
        Task<NcciRuleEntity?> UpdateAsync(string ruleId, NcciRuleEntity entity, CancellationToken ct = default);


    }
}
