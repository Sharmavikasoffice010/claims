using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs
{
    public class ClientPolicyDto
    {
        // Token TTL in seconds; null uses default issuer TTL
        [Range(0, 31536000, ErrorMessage = "TokenTtlSeconds must be between 0 and 31,536,000 (1 year).")]
        public int? TokenTtlSeconds { get; set; }

        // Rate limit per minute (0 means unlimited)
        [Range(0, int.MaxValue)]
        public int RateLimitPerMinute { get; set; } = 60;

        // Daily quota (0 means unlimited)
        [Range(0, int.MaxValue)]
        public int DailyQuota { get; set; } = 0;

        // Optional burst / short window config
        [Range(0, int.MaxValue)]
        public int BurstLimit { get; set; } = 0;

        // Allowed IP ranges in CIDR format
        public List<string> AllowedIpCidrs { get; set; } = new();

        // APIM Product / Plan name this client subscribes to
        [StringLength(100)]
        public string ApimProductId { get; set; }

        public SlaTier SlaTier { get; set; } = SlaTier.Standard;

        // Custom metadata for billing
        public Dictionary<string, string> Metadata { get; set; } = new();
    }
}
