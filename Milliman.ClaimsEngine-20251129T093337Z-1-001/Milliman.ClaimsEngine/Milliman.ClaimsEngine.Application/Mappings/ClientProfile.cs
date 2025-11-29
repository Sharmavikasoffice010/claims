using AutoMapper;
using Milliman.ClaimsEngine.Application.DTOs;
using Milliman.ClaimsEngine.Core.Entities;
using System.Text.Json;

namespace Milliman.ClaimsEngine.Application.Mappings
{
    public class ClientProfile : Profile
    {
        public ClientProfile()
        {

            CreateMap<ClientDto, Client>()
                .ForMember(d => d.PolicyJson, o => o.MapFrom(src => JsonSerializer.Serialize(src.Policy, new JsonSerializerOptions())));

            CreateMap<Client, ClientDto>()
                .ForMember(d => d.Policy, o => o.MapFrom(src => JsonSerializer.Deserialize<ClientPolicyDto>(src.PolicyJson ?? "{}", new JsonSerializerOptions())));
        }
    }
}
