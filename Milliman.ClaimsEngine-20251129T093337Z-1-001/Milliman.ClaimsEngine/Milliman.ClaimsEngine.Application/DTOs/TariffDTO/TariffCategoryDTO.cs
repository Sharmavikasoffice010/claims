using Milliman.ClaimsEngine.Core.Entities.Terrif;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.TariffDTO
{
    public class TariffCategoryDTO
    {
        public int Id { get; set; }
        public string CategoryCode { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public List<TariffMasterDTO> TariffMasters { get; set; } = new List<TariffMasterDTO>();
    }
}
