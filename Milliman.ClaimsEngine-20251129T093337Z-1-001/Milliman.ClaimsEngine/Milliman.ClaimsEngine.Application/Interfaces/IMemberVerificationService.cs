using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Interfaces
{
    public interface IMemberVerificationService
    {
        Task<MemberDto> AddMemberAsync(MemberDto dto, CancellationToken ct = default);
        
    }
}
