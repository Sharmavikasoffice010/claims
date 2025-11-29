using AutoMapper;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Services
{
    public class MemberVerificationService : IMemberVerificationService
    {
        private readonly IMapper _mapper;
        private readonly IMemberRepository _repo;
        private readonly ILogger<MemberVerificationService> _logger;

        public MemberVerificationService(IMapper mapper, IMemberRepository repo, ILogger<MemberVerificationService> logger)
        {
            _mapper = mapper;
            _repo = repo;
            _logger = logger;
        }

        public async Task<MemberDto> AddMemberAsync(MemberDto dto, CancellationToken ct = default)
        {
            try
            {
                var entity = _mapper.Map<MemberEntity>(dto);
                var added = await _repo.AddAsync(entity, ct);
                return _mapper.Map<MemberDto>(added);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Validation error while adding member.");
                throw; // Let controller handle specific message
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while adding member.");
                throw new ApplicationException("An error occurred while adding the member.", ex);
            }
        }

        // Later we add: VerifyMemberAsync...
    }
}
