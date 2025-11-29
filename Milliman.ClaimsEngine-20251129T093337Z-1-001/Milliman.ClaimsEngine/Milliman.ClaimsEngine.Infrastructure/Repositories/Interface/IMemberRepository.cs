using Milliman.ClaimsEngine.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Interface
{
    public interface IMemberRepository
    {
        Task<MemberEntity> AddAsync(MemberEntity entity, CancellationToken ct = default);
        // Baad me add: Task<MemberEntity> GetByIdAsync(string memberId, CancellationToken ct = default);
    }
}
