using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimsResponse
{
    public class AdjudicationDetail
    {
        public string ServiceCode { get; set; }
        public string RuleType { get; set; } // e.g., "Business", "Clinical", "DRG"
        public string RuleApplied { get; set; } // e.g., "EligibilityRule", "MedicalNecessityRule", "DRGValidationRule"
        public string Outcome { get; set; } // e.g., "Approved", "Denied"
        public string Reason { get; set; } // e.g., "DRG code does not match diagnoses"
        public decimal AdjustedAmount { get; set; }
        public bool? DRGValidation { get; set; } // True if DRG matches, False if mismatch, null if not applicable
        public string RuleId { get; internal set; }
        public string Notes { get; internal set; }
    }
}
