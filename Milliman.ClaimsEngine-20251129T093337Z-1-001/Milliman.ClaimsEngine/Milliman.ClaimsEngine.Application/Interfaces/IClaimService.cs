using Milliman.ClaimsEngine.Application.DTOs;
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsResponse;
using Milliman.ClaimsEngine.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Interfaces
{
    public interface IClaimService
    {
        //Task<ClaimCreateDto> GetByClientAndReferenceAsync(string clientId, string claimReference);
        //Task AddAsync(ClaimCreateDto claim);

        Task<ClaimResponse> ProcessClaimAsync(ClaimRequest claimRequest   );

    }
}
