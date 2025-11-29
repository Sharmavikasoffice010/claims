using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.ThirdParty
{
    public interface IFraudBaseAdapter
    {
        Task<FraudResult> CheckAsync(FraudRequest request, CancellationToken ct = default);
    }
    public record FraudRequest(Guid ClaimId, string PayloadJson);
    public record FraudResult(bool IsFraud, decimal FraudScore, string DetailsJson);
}
