using Milliman.ClaimsEngine.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories
{
    public interface IClaimRepository
    {
        //Task<ClaimReques?> GetByClientAndReferenceAsync(string clientId, string claimReference);
        //Task AddAsync(ClaimReques claim);

        Task  ProcessClaimAsync(Claim claim, CancellationToken ct = default);
    }


}
