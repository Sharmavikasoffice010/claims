using Microsoft.Azure.Amqp.Framing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimRequest
{
    public class ProviderInfo
    {
        [Required(ErrorMessage = "ProviderId is required.")]
        public string ProviderId { get; set; } = null!;           // Internal provider id

        [Required(ErrorMessage = "NPI (National Provider Identifier) is required.")]
        public string NPI { get; set; } = null!;               // National Provider Identifier

        [Required(ErrorMessage = "Provider Name is required.")]
        public string ProviderName { get; set; } = null!;

        [Required(ErrorMessage = "Specialty is required.")]
        public string Specialty { get; set; } = null!;
        public bool? IsInNetwork { get; set; } = null!;
        public string? CredentialingStatus { get; set; }    // e.g., Credentialed, Pending
        public string? ContactNumber { get; set; }

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email format.")]
        public string Email { get; set; }= null!;

        public Address Address { get; set; } = null!;
    }
}
