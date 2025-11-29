using System;
using System.ComponentModel.DataAnnotations;

namespace Milliman.ClaimsEngine.Core.Entities
{
    public class MemberEntity
    {
        [Key]
        public Guid Id { get; set; } // Primary Key

        [Required, MaxLength(50)]
        public string MemberId { get; set; } // LIFE_ID

        [Required, MaxLength(200)]
        public string MemberName { get; set; } // MEMBERNAME

        public DateTime DateOfBirth { get; set; } // DATEOFBIRTH

        [MaxLength(10)]
        public string Gender { get; set; } // GENDER

        [MaxLength(50)]
        public string PrincipalMemberId { get; set; } // PRINCIPALMEMBER_ID

        [MaxLength(50)]
        public string Relation { get; set; } // MEMBERRELATION

        [MaxLength(50)]
        public string PolicyId { get; set; } // POLICY_ID

        [MaxLength(50)]
        public string PolicyGroupId { get; set; } // POLICYGROUP_ID

        [MaxLength(200)]
        public string PackageDescription { get; set; } // PACKAGE_DESCRIPTION

        [MaxLength(50)]
        public string PlanType { get; set; } // POLICYTYPE / PORTFOLIO_ID

        public DateTime PolicyEffectiveDate { get; set; } // POLICYEFFECTIVEDATE

        public DateTime PolicyExpiryDate { get; set; } // POLICYEXPIRYDATE
    }
}