using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Shared.Contracts.Events
{
    public record ClaimSubmittedEvent(Guid ClaimId, string ClientId, string ClaimReference, DateTime SubmittedAt);
}
