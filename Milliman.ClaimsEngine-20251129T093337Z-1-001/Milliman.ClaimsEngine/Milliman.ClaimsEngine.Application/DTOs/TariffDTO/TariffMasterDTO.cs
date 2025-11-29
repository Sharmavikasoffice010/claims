using Milliman.ClaimsEngine.Core.Entities.Terrif;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.TariffDTO
{
    public class TariffMasterDTO
    {
        public int Id { get; set; }
        public string ProcedureCode { get; set; } = null!;
        public string ProcedureDesc { get; set; } = null!;
        public string DefaultCurrency { get; set; } = null!;
        public TariffRateDTO? TariffRateDTO { get; set; }
    }
}
