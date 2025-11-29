using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs
{
    public class ClientDto
    {
        public Guid Id { get; set; }
        public string ClientId { get; set; } // external id
        public string DisplayName { get; set; }
        public string ContactEmail { get; set; }
        public AuthProvider AuthProvider { get; set; }
        public ClientPolicyDto Policy { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Description { get; set; }
    }
}
