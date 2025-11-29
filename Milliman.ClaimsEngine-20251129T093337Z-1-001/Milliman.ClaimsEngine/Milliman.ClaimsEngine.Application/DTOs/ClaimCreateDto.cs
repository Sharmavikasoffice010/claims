using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs
{
    public class ClaimCreateDto
    {
        [Required] public string ClaimReference { get; set; } = null!;
        [Required] public string MemberId { get; set; } = null!;
        [Required] public string PolicyNumber { get; set; } = null!;
        [Required] public DateTime ServiceDate { get; set; }
        [Required] public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "USD";
        public List<LineItemDto> LineItems { get; set; } = new();
        public Dictionary<string, string>? Metadata { get; set; }
    }

    public class LineItemDto
    {
        [Required] public string ServiceCode { get; set; } = null!;
        public string? Description { get; set; }
        [Required] public DateTime DateOfService { get; set; }
        [Required] public decimal Amount { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
