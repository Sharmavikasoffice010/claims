using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimsResponse
{
    public class ClaimResponse
    {
        public string ClaimId { get; set; }
        public string Status { get; set; } // e.g., "Approved", "Denied", "Pending", "Partial"
        public decimal ApprovedAmount { get; set; }
        public decimal PaidAmount { get; set; } // After adjustments
        public string CalculatedDRGCode { get; set; } // If your system recalculates DRG
        public List<AdjudicationDetail> Details { get; set; }
        public FraudDetection FraudInfo { get; set; }
        public List<string> ValidationErrors { get; set; } // Field-specific validation issues
        public List<string> Errors { get; set; } // General processing errors
        public DateTime ProcessingDate { get; set; }
        public decimal TotalAdjustedAmount { get; internal set; }
        public string RuleSetVersion { get; internal set; }
        public string AuditId { get; internal set; }
        public string CorrelationId { get; internal set; }
        public List<string> DenialReasons { get; internal set; }
        public string ProcessedBy { get; internal set; }
        public string Notes { get; internal set; }
    }
}
