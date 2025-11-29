using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation
{
    public class RuleListRepository : IRuleListRepository
    {
        private readonly ClaimsDbContext _dbContext;
        private readonly ILogger<RuleListRepository> _logger;

        public RuleListRepository(ClaimsDbContext dbContext, ILogger<RuleListRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<RuleListMaster> AddAsync(RuleListMaster entity, CancellationToken ct = default)
        {
            await _dbContext.RuleListMasters.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<bool> DeleteAsync(string ruleCode, CancellationToken ct = default)
        {
            var rule = await GetByRuleCodeAsync(ruleCode, ct);
            if (rule == null) return false;

            _dbContext.RuleListMasters.Remove(rule);
            await _dbContext.SaveChangesAsync(ct);
            return true;
        }

        public async Task<IEnumerable<RuleListMaster>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.RuleListMasters.AsNoTracking().ToListAsync(ct);
        }

        public async Task<RuleListMaster?> GetByRuleCodeAsync(string ruleCode, CancellationToken ct = default)
        {
            return await _dbContext.RuleListMasters.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Rule_Code == ruleCode, ct);
        }

        public async Task<IEnumerable<RuleListMaster>> GetByCategoryCodeAsync(string categoryCode, CancellationToken ct = default)
        {
            return await _dbContext.RuleListMasters.AsNoTracking()
                .Where(r => r.CategoryCode == categoryCode)
                .ToListAsync(ct);
        }

        public async Task<bool> ExistsByRuleCodeAsync(string categoryCode, string ruleCode, CancellationToken ct = default)
        {
            return await _dbContext.RuleListMasters
                .AnyAsync(r => r.CategoryCode == categoryCode && r.Rule_Code == ruleCode, ct);
        }

        public async Task<RuleListMaster?> UpdateAsync(string ruleCode, RuleListMaster entity, CancellationToken ct = default)
        {
            var rule = await _dbContext.RuleListMasters.FirstOrDefaultAsync(r => r.Rule_Code == ruleCode, ct);
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");


            if (rule == null) return null;

            rule.Description = entity.Description;
            rule.CategoryCode = entity.CategoryCode;
            rule.IsActive = entity.IsActive;
            rule.UpdatedOn = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);

            await _dbContext.SaveChangesAsync(ct);
            return rule;
        }
    }
}
