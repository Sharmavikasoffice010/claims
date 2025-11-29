using AutoMapper;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Services
{
    public class RuleListService : IRuleListService
    {
        private readonly IRuleListRepository _repo;
        private readonly ILogger<RuleListService> _logger;
        private readonly IMapper _mapper;

        public RuleListService(IRuleListRepository repo, ILogger<RuleListService> logger, IMapper mapper)
        {
            _repo = repo;
            _logger = logger;
            _mapper = mapper;
        }

     
        public async Task<RuleListMaster> AddAsync(RuleListMasterDTO dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<RuleListMaster>(dto);

            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);

            entity.CreatedOn = now;
            entity.UpdatedOn = null;

            return await _repo.AddAsync(entity, ct);
        }

       
        public async Task<bool> DeleteAsync(string ruleCode, CancellationToken ct = default)
        {
            return await _repo.DeleteAsync(ruleCode);
        }

      
        public async Task<IEnumerable<RuleListMasterDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var list = await _repo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<RuleListMasterDTO>>(list);
        }

     
        public async Task<RuleListMasterDTO?> GetByRuleCodeAsync(string ruleCode, CancellationToken ct = default)
        {
            var entity = await _repo.GetByRuleCodeAsync(ruleCode, ct);
            if (entity == null) return null;

            return _mapper.Map<RuleListMasterDTO>(entity);
        }

        
        public async Task<IEnumerable<RuleListMasterDTO>> GetByCategoryAsync(string categoryCode, CancellationToken ct = default)
        {
            var list = await _repo.GetByCategoryCodeAsync(categoryCode, ct);
            return _mapper.Map<IEnumerable<RuleListMasterDTO>>(list);
        }

        
        public async Task<bool> ExistsByRuleCodeAsync(string categoryCode, string ruleCode, CancellationToken ct = default)
        {
            return await _repo.ExistsByRuleCodeAsync(categoryCode, ruleCode, ct);
        }

        
        public async Task<RuleListMaster?> UpdateAsync(string ruleCode, RuleListMasterDTO dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<RuleListMaster>(dto);

            var ist = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            entity.UpdatedOn = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ist);

            var updated = await _repo.UpdateAsync(ruleCode, entity, ct);
            return updated;
        }
    }
}
