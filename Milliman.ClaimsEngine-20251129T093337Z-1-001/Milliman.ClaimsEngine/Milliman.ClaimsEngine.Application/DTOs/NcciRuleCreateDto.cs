using System.ComponentModel.DataAnnotations;

namespace Milliman.ClaimsEngine.Application.DTOs
{
    public class NcciRuleCreateDto
    {
        // User will provide only the numeric suffix (e.g. 000212726)
        [Required]
        [RegularExpression(@"^\d{1,9}$", ErrorMessage = "Provide 1-9 digit numeric suffix (e.g. 000212726).")]
        public string RuleNumber { get; set; }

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
