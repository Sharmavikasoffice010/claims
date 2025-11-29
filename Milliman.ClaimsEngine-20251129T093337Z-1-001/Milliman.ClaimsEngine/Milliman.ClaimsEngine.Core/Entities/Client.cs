using Milliman.ClaimsEngine.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{
    public class Client
    {
        public Guid Id { get; set; }
        public string ClientId { get; set; }
        public string DisplayName { get; set; }
        public string ContactEmail { get; set; }
        public string Description { get; set; }
        public AuthProvider AuthProvider { get; set; }
        public bool Active { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string PolicyJson { get; set; } // store ClientPolicyDto as JSON (or normalized columns)
    }
}
