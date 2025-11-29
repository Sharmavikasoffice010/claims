using System.ComponentModel.DataAnnotations;

namespace Milliman.ClaimsEngine.Application.DTOs
{
    public class NcciRuleDto
    {
        public int Id { get; set; } // internal PK

        public string RuleId { get; set; } // full id with prefix
        
        [Required]
        public string RuleType { get; set; }
        [Required]
        public string PrimaryMedCode { get; set; }
        public string PrimaryMedCodeDescription { get; set; }
        [Required]
        public string SecondaryMedCode { get; set; }
        public string SecondaryMedCodeDescription { get; set; }

        public string Modifire { get; set; }
        public string ModifireDescription { get; set; }

        public string PtpEditRationale { get; set; }
    }
}
