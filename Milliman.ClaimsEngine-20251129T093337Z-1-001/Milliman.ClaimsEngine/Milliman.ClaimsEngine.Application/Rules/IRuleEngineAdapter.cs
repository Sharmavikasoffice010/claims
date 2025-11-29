using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Rules
{
    public interface IRuleEngineAdapter
    {
        Task<RuleEngineResult> EvaluateAsync(RuleEngineRequest request, CancellationToken ct = default);
    }
    public record RuleEngineRequest(Guid ClaimId, string PayloadJson);
    public record RuleEngineResult(bool IsAllowed, decimal? PayoutAmount, string DetailsJson);
}
