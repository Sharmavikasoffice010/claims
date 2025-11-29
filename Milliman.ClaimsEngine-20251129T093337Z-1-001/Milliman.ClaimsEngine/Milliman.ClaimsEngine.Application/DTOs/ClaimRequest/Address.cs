using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimRequest
{
    public class Address
    {
        [Required(ErrorMessage = "Street address is required.")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "State is required.")]
        public string State { get; set; } = null!;

        [Required(ErrorMessage = "ZipCode is required.")]
        public string ZipCode { get; set; } = null!;
    }
}
