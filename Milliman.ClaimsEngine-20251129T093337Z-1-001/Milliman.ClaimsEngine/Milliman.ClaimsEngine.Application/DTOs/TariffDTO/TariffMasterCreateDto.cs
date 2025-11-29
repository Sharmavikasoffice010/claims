using Milliman.ClaimsEngine.Core.Entities.Terrif;
using System;

namespace Milliman.ClaimsEngine.Application.DTOs.TariffDTO
{
    public class TariffMasterCreateDto
    {
        public int Id { get; set; }
        public string ProcedureCode { get; set; } = null!;
        public string ProcedureDesc { get; set; } = null!;
        public string DefaultCurrency { get; set; } = null!;
        public TariffRateDTO? TariffRateDTO { get; set; } // Optional
    }
}