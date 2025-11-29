using Milliman.ClaimsEngine.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Interfaces
{
    public interface IAdjudicationOrchestrator
    {
        Task<AdjudicationResultDto> AdjudicateAsync(Guid claimId, CancellationToken ct = default);
    }
}
