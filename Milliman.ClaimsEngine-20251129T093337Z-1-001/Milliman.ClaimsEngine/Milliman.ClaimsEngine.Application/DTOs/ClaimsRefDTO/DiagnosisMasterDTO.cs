using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO
{
    public class DiagnosisMasterDTO
    {
        
        public int? DiagnosisId { get; set; }

        public string SecondaryCode { get; set; }
        public string Description { get; set; }
        public string? BodyPart { get; set; }
        public string? SeverityLevel { get; set; }

        public bool IsActive { get; set; }
    }
}