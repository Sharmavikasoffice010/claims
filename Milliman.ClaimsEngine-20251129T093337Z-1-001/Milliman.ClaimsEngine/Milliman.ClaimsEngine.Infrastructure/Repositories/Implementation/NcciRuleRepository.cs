// Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation/NcciRuleRepository.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation
{
    public class NcciRuleRepository : INcciRuleRepository
    {
        private readonly ClaimsDbContext _db;
        private readonly ILogger<NcciRuleRepository> _logger;

        public NcciRuleRepository(ClaimsDbContext db, ILogger<NcciRuleRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<NcciRuleEntity> AddAsync(NcciRuleEntity entity, CancellationToken ct = default)
        {
            if (await ExistsByRuleIdAsync(entity.RuleId, ct))
            {
                throw new ArgumentException($"RuleId '{entity.RuleId}' already exists.");
            }

            await _db.NcciRules.AddAsync(entity, ct);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<NcciRuleEntity?> GetByRuleIdAsync(string ruleId, CancellationToken ct = default)
        {
            return await _db.NcciRules.AsNoTracking().FirstOrDefaultAsync(x => x.RuleId == ruleId, ct);
        }

        public async Task<IEnumerable<NcciRuleEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.NcciRules.AsNoTracking().ToListAsync(ct);
        }

        public async Task<bool> ExistsByRuleIdAsync(string ruleId, CancellationToken ct = default)
        {
            return await _db.NcciRules.AnyAsync(x => x.RuleId == ruleId, ct);
        }

        public async Task<bool> DeleteAsync(string ruleId, CancellationToken ct = default)
        {
            var entity = await _db.NcciRules.FirstOrDefaultAsync(x => x.RuleId == ruleId, ct);
            if (entity == null) return false;
            _db.NcciRules.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<NcciRuleEntity?> UpdateAsync(string ruleId, NcciRuleEntity entity, CancellationToken ct = default)
        {
            var existing = await _db.NcciRules.FirstOrDefaultAsync(x => x.RuleId == ruleId, ct);
            if (existing == null) return null;

            // update allowed fields
            existing.RuleType = entity.RuleType;
            existing.PrimaryMedCode = entity.PrimaryMedCode;
            existing.PrimaryMedCodeDescription = entity.PrimaryMedCodeDescription;
            existing.SecondaryMedCode = entity.SecondaryMedCode;
            existing.SecondaryMedCodeDescription = entity.SecondaryMedCodeDescription;
            existing.Modifire = entity.Modifire;
            existing.ModifireDescription = entity.ModifireDescription;
            existing.PtpEditRationale = entity.PtpEditRationale;

            await _db.SaveChangesAsync(ct);
            return existing;
        }
    }
}
