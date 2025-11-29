using AutoMapper;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Services
{
    public class DiagnosisMasterService : IDiagnosisMasterService
    {
        private readonly IDiagnosisMasterRepository _repo;
        private readonly IMapper _mapper;
        private readonly ILogger<DiagnosisMasterService> _logger;

        public DiagnosisMasterService(IDiagnosisMasterRepository repo, IMapper mapper, ILogger<DiagnosisMasterService> logger)
        {
            _repo = repo;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<DiagnosisMasterDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var data = await _repo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DiagnosisMasterDTO>>(data);
        }

        public async Task<DiagnosisMasterDTO?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var item = await _repo.GetByIdAsync(id, ct);
            return item == null ? null : _mapper.Map<DiagnosisMasterDTO>(item);
        }

        public async Task<DiagnosisMasterDTO> AddAsync(DiagnosisMasterDTO dto, CancellationToken ct = default)
        {
            //if (await _repo.ExistsAsync(dto.SecondaryCode, ct))
            //    throw new Exception("Secondary Code already exists.");

            var entity = _mapper.Map<DiagnosisMaster>(dto);
            var created = await _repo.AddAsync(entity, ct);

            return _mapper.Map<DiagnosisMasterDTO>(created);
        }

        public async Task<DiagnosisMasterDTO?> UpdateAsync(int id, DiagnosisMasterDTO dto, CancellationToken ct = default)
        {
            dto.DiagnosisId = id;

            var updated = await _repo.UpdateAsync(_mapper.Map<DiagnosisMaster>(dto), ct);
            return updated == null ? null : _mapper.Map<DiagnosisMasterDTO>(updated);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
            => await _repo.DeleteAsync(id, ct);
    }
}
