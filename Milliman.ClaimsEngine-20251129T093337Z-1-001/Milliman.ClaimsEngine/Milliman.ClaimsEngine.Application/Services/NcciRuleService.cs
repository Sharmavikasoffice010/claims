using AutoMapper;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Services
{
    public class NcciRuleService : INcciRuleService
    {
        private readonly INcciRuleRepository _repo;
        private readonly IMapper _mapper;
        private readonly ILogger<NcciRuleService> _logger;

        public NcciRuleService(INcciRuleRepository repo, IMapper mapper, ILogger<NcciRuleService> logger)
        {
            _repo = repo;
            _mapper = mapper;
            _logger = logger;
        }

        // -----------------------------
        // CREATE
        // -----------------------------
        public async Task<NcciRuleDTO> AddRuleAsync(NcciRuleDTO dto, CancellationToken ct = default)
        {
            if (await _repo.ExistsByRuleIdAsync(dto.RuleId, ct))
                throw new ArgumentException("RuleId already exists.");

            var entity = _mapper.Map<NcciRuleEntity>(dto);
            var created = await _repo.AddAsync(entity, ct);

            return _mapper.Map<NcciRuleDTO>(created);
        }

        // -----------------------------
        // GET BY RULE_ID
        // -----------------------------
        public async Task<NcciRuleDTO?> GetRuleAsync(string ruleId, CancellationToken ct = default)
        {
            var entity = await _repo.GetByRuleIdAsync(ruleId, ct);
            return entity == null ? null : _mapper.Map<NcciRuleDTO>(entity);
        }

        // -----------------------------
        // GET ALL
        // -----------------------------
        public async Task<IEnumerable<NcciRuleDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var list = await _repo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<NcciRuleDTO>>(list);
        }

        // -----------------------------
        // UPDATE
        // -----------------------------
        public async Task<NcciRuleDTO?> UpdateAsync(string ruleId, NcciRuleDTO dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<NcciRuleEntity>(dto);

            // We update using ruleId (PK)
            var updated = await _repo.UpdateAsync(ruleId, entity);

            return updated == null ? null : _mapper.Map<NcciRuleDTO>(updated);
        }

        // -----------------------------
        // DELETE
        // -----------------------------
        public async Task<bool> DeleteAsync(string ruleId, CancellationToken ct = default)
        {
            return await _repo.DeleteAsync(ruleId, ct);
        }
    }
}
