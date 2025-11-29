using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation
{
    public class MemberRepository : IMemberRepository
    {
        private readonly ClaimsDbContext _db;
        private readonly ILogger<MemberRepository> _logger;

        public MemberRepository(ClaimsDbContext db, ILogger<MemberRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<MemberEntity> AddAsync(MemberEntity entity, CancellationToken ct = default)
        {
            if (await _db.Members.AnyAsync(m => m.MemberId == entity.MemberId, ct))
            {
                throw new ArgumentException($"Member with ID '{entity.MemberId}' already exists.");
            }

            await _db.Members.AddAsync(entity, ct);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        // Baad me add: GetByIdAsync...
    }
}
