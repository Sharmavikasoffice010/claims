using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs
{
    public class AdjudicationResultDto
    {
        public Guid Id { get; set; }
        public Guid ClaimId { get; set; }
        public string Decision { get; set; } = null!;
        public decimal? PayoutAmount { get; set; }
        public string? DetailsJson { get; set; }
        public string RuleSetVersion { get; set; } = "v1";
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }
}
