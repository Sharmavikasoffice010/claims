using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{
    public class ClaimLineItem
    {
        public Guid Id { get; set; }
        public Guid ClaimId { get; set; }
        public string ServiceCode { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime DateOfService { get; set; }
        public decimal Amount { get; set; }
        public int Quantity { get; set; }
        public ClaimReques? Claim { get; set; }
    }
}
