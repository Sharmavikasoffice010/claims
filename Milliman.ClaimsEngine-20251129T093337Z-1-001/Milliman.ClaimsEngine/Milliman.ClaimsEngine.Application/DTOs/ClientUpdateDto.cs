using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs
{
    public class ClientUpdateDto
    {
        [Required]
        public Guid Id { get; set; } // DB ID

        [StringLength(100)]
        public string DisplayName { get; set; }

        [EmailAddress]
        public string ContactEmail { get; set; }

        public ClientPolicyDto Policy { get; set; }

        public bool? Active { get; set; }
        public string Description { get; set; }
    }
}
