using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

using Milliman.ClaimsEngine.Application.DTOs;
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;

namespace Milliman.ClaimsEngine.Application.Validation
{
    public class ClaimRequestValidator : AbstractValidator<ClaimRequest>
    {
        public ClaimRequestValidator()
        {
            RuleFor(x => x.ClaimId)
                .NotEmpty().WithMessage("ClaimId is required");

            RuleFor(x => x.ClaimType)
                .NotEmpty().WithMessage("ClaimType is required")
                .Must(ct => ct is "Inpatient" or "Outpatient" or "Professional")
                .WithMessage("ClaimType must be Inpatient, Outpatient, or Professional");

            RuleFor(x => x.Patient)
                .NotNull().WithMessage("Patient information is required")
                .ChildRules(patient =>
                {
                    patient.RuleFor(p => p.FirstName).NotEmpty().WithMessage("Patient first name is required");
                    patient.RuleFor(p => p.LastName).NotEmpty().WithMessage("Patient last name is required");
                    patient.RuleFor(p => p.MemberId).NotEmpty().WithMessage("Patient MemberId is required");
                });

            //RuleFor(x => x.Provider)
            //    .NotNull().WithMessage("Rendering provider is required")
            //    .ChildRules(provider =>
            //    {
            //        provider.RuleFor(p => p.ProviderId).NotEmpty().WithMessage("ProviderId is required");
            //    });

            RuleForEach(x => x.ServiceLines).ChildRules(sl =>
            {
                sl.RuleFor(s => s.ServiceCode).NotEmpty().WithMessage("ServiceCode is required");
                sl.RuleFor(s => s.ChargeAmount).GreaterThan(0).WithMessage("ChargeAmount must be greater than 0");
                sl.RuleFor(s => s.ServiceDate).NotEmpty().WithMessage("ServiceDate is required");
            });

            RuleFor(x => x.TotalCharge)
                .GreaterThan(0).WithMessage("TotalCharge must be greater than 0");

            RuleFor(x => x.SubmissionDate)
                .NotEmpty().WithMessage("SubmissionDate is required");

            RuleFor(x => x.DateOfDischarge)
                .GreaterThanOrEqualTo(x => x.DateOfAdmission ?? DateTime.MinValue)
                .When(x => x.DateOfAdmission.HasValue && x.DateOfDischarge.HasValue)
                .WithMessage("DateOfDischarge must be after DateOfAdmission for inpatient claims");
        }
    }
}
