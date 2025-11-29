using Microsoft.Azure.Amqp.Framing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimRequest
{
    public class PatientInfo
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string MemberId { get; set; } // Insurance member ID
        public string Gender { get; set; } // e.g., "M", "F", "O"
        public Address Address { get; set; }
        public string ComorbidityStatus { get; set; } // Optional: e.g., "CC", "MCC" for DRG calculation
        public string MemberName { get; set; }
        public string NationalId { get; set; }             // e.g., Passport, UID
        public string RelationshipToSubscriber { get; set; } // Self, Spouse, Child
        public string SubscriberId { get; set; }          // Primary policy holder
        public string ContactNumber { get; set; }
        public string Email { get; set; }

        public bool? IsActive { get; set; }
    }
}
