namespace Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO
{
    public class NcciRuleDTO
    {
        public string RuleId { get; set; }   // Primary Key (String)
        public string RuleType { get; set; }
        public string PrimaryMedCode { get; set; }
        public string PrimaryMedCodeDescription { get; set; }
        public string SecondaryMedCode { get; set; }
        public string SecondaryMedCodeDescription { get; set; }
        public string Modifire { get; set; }
        public string ModifireDescription { get; set; }
        public string PtpEditRationale { get; set; }
    }
}
