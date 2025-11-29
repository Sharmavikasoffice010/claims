using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{

    public enum ClaimStatus { Received, QueuedForAdjudication, Processing, Paid, Denied, NeedsInfo }

    public class ClaimReques
    {
        public Guid Id { get; set; }
        public string ClaimReference { get; set; } = null!;
        public string ClientId { get; set; } = null!;
        public string MemberId { get; set; } = null!;
        public string PolicyNumber { get; set; } = null!;
        public DateTime? ServiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "USD";
        public ClaimStatus Status { get; set; } = ClaimStatus.Received;
        public string? MetadataJson { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "system";
        public List<ClaimLineItem> LineItems { get; set; } = new();
    }
}
