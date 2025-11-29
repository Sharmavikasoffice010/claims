using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs
{
    public enum AuthProvider { AzureAD, Custom }
    public enum SlaTier { Free, Standard, Premium }
    public class ClientCreateDto
    {
        [Required, StringLength(100)]
        public string DisplayName { get; set; }

        [Required, StringLength(100)]
        public string ClientId { get; set; } // GUID or human readable id

        [Required]
        public AuthProvider AuthProvider { get; set; }

        [Required]
        public ClientPolicyDto Policy { get; set; }

        [EmailAddress]
        public string ContactEmail { get; set; }

        public string Description { get; set; }
    }

   
}
