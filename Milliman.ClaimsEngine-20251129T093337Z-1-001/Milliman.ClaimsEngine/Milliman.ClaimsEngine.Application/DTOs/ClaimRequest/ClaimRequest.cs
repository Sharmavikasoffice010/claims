using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Milliman.ClaimsEngine.Application.DTOs.ClaimRequest
{

    public class ClaimRequest
    {
        // Header / metadata
        public required string BusinessKey { get; set; }            // Source System Business Key
        public required string SourceSystem { get; set; }           // e.g., "HIS", "TPA", "ProviderPortal"
        public required string SubmissionType { get; set; }         // e.g., "Electronic", "Paper"
        public DateTime? ClaimSubmissionDate { get; set; }
        public required string Currency { get; set; }
        public  string? Locale { get; set; } 
        public required string ClaimId { get; set; } // Unique identifier for the claim
        public required string ClaimType { get; set; } // e.g., "Inpatient", "Outpatient", "Professional"
        public required PatientInfo Patient { get; set; }
        public List<ServiceLine>? ServiceLines { get; set; }
        public List<string>? DiagnosisCodes { get; set; } // Claim-level ICD codes (primary first, e.g., ["I10", "E11.9"])
        public List<string>? ProcedureCodes { get; set; } // Claim-level procedures (e.g., ICD-10-PCS like ["0DJ08ZZ"])
        public string? DRGCode { get; set; } // DRG code for inpatient claims (e.g., "470" for Major Joint Replacement)
        public string? PriorAuthNumber { get; set; } // Pre-authorization number
        public DateTime? DateOfAdmission { get; set; } // For inpatient
        public DateTime? DateOfDischarge { get; set; } // For inpatient
        public decimal TotalCharge { get; set; }
        public DateTime SubmissionDate { get; set; }


        // Claim lifecycle info
        public decimal? ClaimedAmount { get; set; }
        public decimal? AllowedAmount { get; set; }
        public decimal? NetPayableAmount { get; set; }
        public string? ClaimStatus { get; set; }            // e.g., Submitted, Adjudicated, Paid, Denied
        public string? PaymentStatus { get; set; }          // e.g., Pending, Paid, Rejected

       
        // Provider Verification (Provider sheet)
        public ProviderInfo BillingProvider { get; set; } = new ProviderInfo();

        public PaymentInfo PaymentInfo { get; set; } = new PaymentInfo(); 

        public AuthorizationInfo AuthorizationInfo { get; set; } = new AuthorizationInfo();
        public PolicyInfo PolicyInfo { get; set; } = new PolicyInfo();

        public ProviderInfo? Provider { get; set; }  // Referring or attending provider (if applicable)
        public ProviderInfo? ReferringProvider { get; set; }  // Referring or attending provider (if applicable)
        // Additional fields for integration (e.g., rule engine inputs)

        public Dictionary<string, object> CustomAttributes { get; set; } // For rule engine, fraud, or clinical checks





    }
}
