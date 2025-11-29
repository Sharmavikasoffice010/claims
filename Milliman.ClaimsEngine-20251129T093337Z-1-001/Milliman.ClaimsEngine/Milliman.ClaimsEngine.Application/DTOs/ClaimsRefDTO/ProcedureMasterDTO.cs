using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO
{
    public class ProcedureMasterDTO
    {
      
        public int? ProcedureId { get; set; }
        public string PrimaryCode { get; set; }
        public string Description { get; set; }
        public string? Category { get; set; }
        public string GenderApplicable { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
        public bool IsActive { get; set; }
    }
}
