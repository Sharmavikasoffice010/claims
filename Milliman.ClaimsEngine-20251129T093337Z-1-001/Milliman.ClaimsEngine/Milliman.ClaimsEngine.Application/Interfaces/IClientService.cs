using Milliman.ClaimsEngine.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Interfaces
{
    public interface IClientService
    {
        Task<ClientDto> CreateAsync(ClientDto input);
        Task<ClientDto?> GetByIdAsync(Guid id);
        Task<PagedResult<ClientDto>> GetListAsync(int page, int pageSize, string? filter);
        Task<ClientDto> UpdateAsync(Guid id, ClientDto input);
        Task DeleteAsync(Guid id);
        //Task<ProvisionJobDto> ProvisionToApimAsync(Guid clientId, bool force);
       // Task<string> PreviewPolicyAsync(Guid clientId);
    }
    public record ProvisionJobDto(Guid JobId, string Status, string? Message, DateTime? StartedAt, DateTime? FinishedAt);


    public record PagedResult<T>(List<T> Items, int Page, int PageSize, long Total);
}
