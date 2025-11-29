using System;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO
{
    public class RuleListMasterDTO
    {
       
        public string CategoryCode { get; set; } = null!;
        public string Rule_Code { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
      
        public bool IsActive { get; set; } = true;
    }
}
