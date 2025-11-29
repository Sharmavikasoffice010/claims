using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimRequest
{
    public class MemberDto
    {
        [Required]
        public string MemberId { get; set; }

        [Required]
        public string MemberName { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; }

        public string PrincipalMemberId { get; set; }

        public string Relation { get; set; }

        public string PolicyId { get; set; }

        public string PolicyGroupId { get; set; }

        public string PackageDescription { get; set; }

        public string PlanType { get; set; }

        [Required]
        public DateTime PolicyEffectiveDate { get; set; }

        [Required]
        public DateTime PolicyExpiryDate { get; set; }
    }
}
