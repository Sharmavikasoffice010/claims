
using AutoMapper;
using Milliman.ClaimsEngine.Application.DTOs;
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using Milliman.ClaimsEngine.Application.DTOs.TariffDTO;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using Milliman.ClaimsEngine.Core.Entities.Terrif;
using System.Text.Json;

namespace Milliman.ClaimsEngine.Application.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Client & Policy
            CreateMap<ClientDto, Client>()
                .ForMember(d => d.PolicyJson, o => o.MapFrom(src => JsonSerializer.Serialize(src.Policy, new JsonSerializerOptions())));
            CreateMap<Client, ClientDto>()
                .ForMember(d => d.Policy, o => o.MapFrom(src => JsonSerializer.Deserialize<ClientPolicyDto>(src.PolicyJson ?? "{}", new JsonSerializerOptions())));

            // ProviderInfo
            CreateMap<ProviderInfo, ProviderInfoEntity>()
                .ForMember(dest => dest.ProviderId, opt => opt.MapFrom(src => src.ProviderId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.ProviderName))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(dest => dest.AddressId, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.ProviderId, opt => opt.MapFrom(src => src.ProviderId))
                .ForMember(dest => dest.ProviderName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address));
            CreateMap<Address, AddressEntity>().ReverseMap();
            CreateMap<MemberDto, MemberEntity>().ReverseMap();

            // ================================
            // TARIFF MAPPINGS – FULLY FIXED
            // ================================
            // === DTO → Entity (Create / Update) ===
            CreateMap<TariffCategoryDTO, TariffCategory>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // DB generates
                .ForMember(dest => dest.TariffMasters, opt => opt.MapFrom(src => src.TariffMasters));

            CreateMap<TariffMasterDTO, TariffMaster>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // DB generates
                .ForMember(dest => dest.TariffCategory, opt => opt.Ignore()) // FK set in repo
                .ForMember(dest => dest.TariffRate, opt => opt.MapFrom(src => src.TariffRateDTO));

            CreateMap<TariffMasterCreateDto, TariffMaster>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // DB generates
                .ForMember(dest => dest.TariffCategory, opt => opt.Ignore()) // FK set in repo
                .ForMember(dest => dest.TariffRate, opt => opt.MapFrom(src => src.TariffRateDTO));

            CreateMap<TariffMasterUpdateDto, TariffMaster>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID from route
                .ForMember(dest => dest.TariffCategory, opt => opt.Ignore())
                .ForMember(dest => dest.TariffRate, opt => opt.MapFrom(src => src.TariffRateDTO));

            CreateMap<TariffRateDTO, TariffRate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.TariffMaster, opt => opt.Ignore()) // FK set in repo
                .ForMember(dest => dest.ProviderTariffOverride, opt => opt.MapFrom(src => src.ProviderTariffOverrideDTO));

            CreateMap<ProviderTariffOverrideDTO, ProviderTariffOverride>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.TariffRate, opt => opt.Ignore()); // FK set in repo

            // === Entity → DTO (Get / Return) ===
            CreateMap<TariffCategory, TariffCategoryDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TariffMasters, opt => opt.MapFrom(src => src.TariffMasters));

            CreateMap<TariffMaster, TariffMasterDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TariffRateDTO, opt => opt.MapFrom(src => src.TariffRate));

            CreateMap<TariffRate, TariffRateDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ProviderTariffOverrideDTO, opt => opt.MapFrom(src => src.ProviderTariffOverride));

            CreateMap<ProviderTariffOverride, ProviderTariffOverrideDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id));

            CreateMap<NcciRuleEntity, NcciRuleDto>().ReverseMap();

            CreateMap<NcciRuleCreateDto, NcciRuleEntity>()
              
                .ForMember(d => d.RuleId, opt => opt.Ignore());

            CreateMap<NcciRuleUpdateDto, NcciRuleEntity>();


            #region ClaimsRef

            CreateMap<Category, CategoryDTO>().ReverseMap();

            CreateMap<RuleListMaster, RuleListMasterDTO>().ReverseMap();

            CreateMap<NcciRuleEntity, NcciRuleDTO>().ReverseMap();

            CreateMap<ProcedureMaster, ProcedureMasterDTO>().ReverseMap();

            CreateMap<DiagnosisMaster, DiagnosisMasterDTO>().ReverseMap();


            #endregion

        }
    }
}