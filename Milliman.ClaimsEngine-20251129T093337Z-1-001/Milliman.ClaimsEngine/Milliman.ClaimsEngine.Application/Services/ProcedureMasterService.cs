using AutoMapper;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Application.Services;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
namespace Milliman.ClaimsEngine.Application.Services
{
    public class ProcedureMasterService : IProcedureMasterService
    {
        private readonly IProcedureMasterRepository _repo;
        private readonly IMapper _mapper;
        private readonly ILogger<ProcedureMasterService> _logger;
        public ProcedureMasterService(IProcedureMasterRepository repo, IMapper mapper, ILogger<ProcedureMasterService> logger)
        {
            _repo = repo;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<ProcedureMasterDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var data = await _repo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ProcedureMasterDTO>>(data);
        }

        public async Task<ProcedureMasterDTO?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var item = await _repo.GetByIdAsync(id, ct);
            return item == null ? null : _mapper.Map<ProcedureMasterDTO>(item);
        }

        public async Task<ProcedureMasterDTO> AddAsync(ProcedureMasterDTO dto, CancellationToken ct = default)
        {
            if (await _repo.ExistsAsync(dto.PrimaryCode, ct))
                throw new Exception("Primary Code already exists.");

            var entity = _mapper.Map<ProcedureMaster>(dto);
            var created = await _repo.AddAsync(entity, ct);
            return _mapper.Map<ProcedureMasterDTO>(created);
        }

        public async Task<ProcedureMasterDTO?> UpdateAsync(int id, ProcedureMasterDTO dto, CancellationToken ct = default)
        {
            dto.ProcedureId = id;
            var updated = await _repo.UpdateAsync(_mapper.Map<ProcedureMaster>(dto), ct);
            return updated == null ? null : _mapper.Map<ProcedureMasterDTO>(updated);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
            => await _repo.DeleteAsync(id, ct);
    }

}