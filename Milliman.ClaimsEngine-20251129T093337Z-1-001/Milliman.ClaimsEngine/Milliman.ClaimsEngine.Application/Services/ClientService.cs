using Milliman.ClaimsEngine.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Application.DTOs;
using Milliman.ClaimsEngine.Core.Entities;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Infrastructure.Repositories;


namespace Milliman.ClaimsEngine.Application.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _repo;
       // private readonly IApimProvisioner _apimProvisioner;
        private readonly IMapper _mapper;
        private readonly ILogger<ClientService> _logger;

        public ClientService(
            IClientRepository repo,
           // IApimProvisioner apimProvisioner,
            IMapper mapper,
            ILogger<ClientService> logger)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            //_apimProvisioner = apimProvisioner ?? throw new ArgumentNullException(nameof(apimProvisioner));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ClientDto> CreateAsync(ClientDto input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));

            if (await _repo.ExistsByClientIdAsync(input.ClientId))
                throw new InvalidOperationException($"Client with id '{input.ClientId}' already exists.");

            var entity = _mapper.Map<Client>(input);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;

            await _repo.AddAsync(entity);
            var dto = _mapper.Map<ClientDto>(entity);
            return dto;
        }

        public async Task<ClientDto?> GetByIdAsync(Guid id)
        {
            var client = await _repo.GetByIdAsync(id);
            if (client == null) return null;
            return _mapper.Map<ClientDto>(client);
        }

        public async Task<PagedResult<ClientDto>> GetListAsync(int page, int pageSize, string? filter)
        {
            var (items, total) = await _repo.GetPagedAsync(page, pageSize, filter);
            var dtos = items.Select(c => _mapper.Map<ClientDto>(c)).ToList();
            return new PagedResult<ClientDto>(dtos, page, pageSize, total);
        }

        public async Task<ClientDto> UpdateAsync(Guid id, ClientDto input)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException("Client not found.");

            // map allowed fields (avoid overwriting CreatedAt etc)
            existing.DisplayName = input.DisplayName;
            existing.ContactEmail = input.ContactEmail;
            existing.PolicyJson = _mapper.Map<string?>(input.Policy); // or convert appropriately
            existing.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(existing);
            return _mapper.Map<ClientDto>(existing);
        }

        public async Task DeleteAsync(Guid id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException("Client not found.");
            await _repo.DeleteAsync(id);
        }

        //public async Task<ProvisionJobDto> ProvisionToApimAsync(Guid clientId, bool force)
        //{
        //    // ensure client exists
        //    var client = await _repo.GetByIdAsync(clientId) ?? throw new KeyNotFoundException("Client not found.");
        //    var policyJson = client.PolicyJson ?? "{}";

        //    // Use APIM provisioner to turn policyJson into APIM policy and provision
        //    var previewXml = await _apimProvisioner.PreviewPolicyForClientAsync(clientId, policyJson);
        //    var job = await _apimProvisioner.ProvisionClientPolicyAsync(clientId, previewXml, force);

        //    // return job metadata to caller
        //    return job;
        //}

        //public async Task<string> PreviewPolicyAsync(Guid clientId)
        //{
        //    var client = await _repo.GetByIdAsync(clientId) ?? throw new KeyNotFoundException("Client not found.");
        //    var policyJson = client.PolicyJson ?? "{}";
        //    var xml = await _apimProvisioner.PreviewPolicyForClientAsync(clientId, policyJson);
        //    return xml;
        //}
    }
}
