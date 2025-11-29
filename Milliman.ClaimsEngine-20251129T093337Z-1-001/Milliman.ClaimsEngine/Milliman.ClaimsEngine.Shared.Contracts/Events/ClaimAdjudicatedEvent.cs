using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Shared.Contracts.Events
{
    public record ClaimAdjudicatedEvent(Guid ClaimId, string ClientId, string ClaimReference, string Decision, decimal? PayoutAmount, string? Details, DateTime ProcessedAt);
}
