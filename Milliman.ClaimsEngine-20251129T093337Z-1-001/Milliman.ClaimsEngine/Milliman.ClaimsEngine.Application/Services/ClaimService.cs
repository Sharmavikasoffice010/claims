using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Azure.Core;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Application.DTOs;
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsResponse;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Infrastructure.Repositories;
using System.Globalization;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation;
namespace Milliman.ClaimsEngine.Application.Services
{
    public class ClaimService : IClaimService
    {
        private readonly Milliman.ClaimsEngine.Infrastructure.Repositories.IClaimRepository _repo;
        // private readonly IApimProvisioner _apimProvisioner;
        private readonly IMapper _mapper;
        private readonly ILogger<ClaimService> _logger;
        private readonly IProviderRepository _providerRepository;

        public ClaimService(
            IClaimRepository repo,
            // IApimProvisioner apimProvisioner,
            IMapper mapper,
            ILogger<ClaimService> logger, IProviderRepository providerRepository)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            //_apimProvisioner = apimProvisioner ?? throw new ArgumentNullException(nameof(apimProvisioner));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _providerRepository = providerRepository;
        }



        public async Task<ClaimCreateDto> AddAsync(ClaimCreateDto claim)
        {
            if (claim == null) throw new ArgumentNullException(nameof(claim));

            //if (await _repo.ExistsByClientIdAsync(input.ClientId))
            //    throw new InvalidOperationException($"Client with id '{input.ClientId}' already exists.");

            var entity = _mapper.Map<ClaimReques>(claim);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;

            // await _repo.AddAsync(entity);

            var dto = _mapper.Map<ClaimCreateDto>(entity);
            return dto;
        }

        public Task<ClaimCreateDto> GetByClientAndReferenceAsync(string clientId, string claimReference)
        {
            throw new NotImplementedException();
        }

        //public async Task<ClaimResponse> ProcessClaimAsync1(ClaimRequest request)
        //{
        //    if (request == null) throw new ArgumentNullException(nameof(request));

        //    var claim = new ClaimsEngine.Core.Entities.Claim()
        //    {
        //        Id = Guid.NewGuid(),
        //        ClaimId = request.ClaimId,
        //        ClaimType = request.ClaimType,
        //    };

        //    var patient = new Core.Entities.PatientInfo
        //    {
        //        Id = Guid.NewGuid(),
        //        FirstName = request.Patient.FirstName,
        //        LastName = request.Patient.LastName,
        //        DateOfBirth = request.Patient.DateOfBirth,
        //        MemberId = request.Patient.MemberId,
        //        Gender = request.Patient.Gender,
        //        ComorbidityStatus = request.Patient.ComorbidityStatus,
        //        Address = new Core.Entities.Address
        //        {
        //            Id = Guid.NewGuid(),
        //            Street = request.Patient.Address.Street,
        //            City = request.Patient.Address.City,
        //            State = request.Patient.Address.State,
        //            ZipCode = request.Patient.Address.ZipCode
        //        }
        //    };
        //    claim.Patient = patient;

        //    if (request.Provider != null)
        //    {
        //        var provider = new Core.Entities.ProviderInfo
        //        {
        //            Id = Guid.NewGuid(),
        //            ProviderIdExternal = request.Provider.ProviderId,
        //            Name = request.Provider.Name,
        //            Address = new Core.Entities.Address
        //            {
        //                Id = Guid.NewGuid(),
        //                Street = request.Provider.Address.Street,
        //                City = request.Provider.Address.City,
        //                State = request.Provider.Address.State,
        //                ZipCode = request.Provider.Address.ZipCode
        //            }
        //        };
        //        claim.Provider = provider;
        //    }
        //    if (request.BillingProvider != null)
        //    {
        //        var billingProvider = new Core.Entities.ProviderInfo
        //        {
        //            Id = Guid.NewGuid(),
        //            ProviderIdExternal = request.BillingProvider.ProviderId,
        //            Name = request.BillingProvider.Name,
        //            Address = new Core.Entities.Address
        //            {
        //                Id = Guid.NewGuid(),
        //                Street = request.BillingProvider.Address.Street,
        //                City = request.BillingProvider.Address.City,
        //                State = request.BillingProvider.Address.State,
        //                ZipCode = request.BillingProvider.Address.ZipCode
        //            }
        //        };
        //        claim.BillingProvider = billingProvider;
        //    }

        //    if (request.ReferringProvider != null)
        //    {
        //        var referringProvider = new Core.Entities.ProviderInfo
        //        {
        //            Id = Guid.NewGuid(),
        //            ProviderIdExternal = request.ReferringProvider.ProviderId,
        //            Name = request.ReferringProvider.Name,
        //            Address = new Core.Entities.Address
        //            {
        //                Id = Guid.NewGuid(),
        //                Street = request.ReferringProvider.Address.Street,
        //                City = request.ReferringProvider.Address.City,
        //                State = request.ReferringProvider.Address.State,
        //                ZipCode = request.ReferringProvider.Address.ZipCode
        //            }
        //        };
        //        claim.ReferringProvider = referringProvider;
        //    }
        //    var payer = new Core.Entities.PayerInfo
        //    {
        //        Id = Guid.NewGuid(),
        //        PayerIdExternal = request.Payer.PayerId,
        //        Name = request.Payer.Name
        //    };

        //    claim.Payer = payer;

        //    claim.TotalCharge = request.TotalCharge;
        //    claim.SubmissionDate = request.SubmissionDate;
        //    claim.CustomAttributes = request.CustomAttributes;


        //    foreach (var serviceline in request.ServiceLines)
        //    {
        //        var sl = new Core.Entities.ServiceLine
        //        {
        //            Id = Guid.NewGuid(),
        //            ClaimId = claim.Id, // Will be set to Claim.Id after creation
        //            ServiceCode = serviceline.ServiceCode, // Ensure ServiceLineCode is a property of sl
        //            ProcedureCode = serviceline.ProcedureCode, // Ensure ProcedureLineCode is a property of sl
        //            ServiceDate = serviceline.ServiceDate, // Ensure ServiceDate is a property of sl
        //            ChargeAmount = serviceline.ChargeAmount, // Ensure ChargeAmount is a property of sl
        //            Quantity = serviceline.Quantity, // Ensure Quantity is a property of sl
        //           // Modifiers = serviceline., // Ensure ModifierList is a property of sl
        //            DiagnosisPointers = serviceline.DiagnosisPointers?.Select(dp => new ServiceLineDiagnosisPointer
        //            {
        //                Id = Guid.NewGuid(),
        //                PointerValue = dp
        //            }).ToList()
        //        };
        //        claim.ServiceLines.Add(sl);
        //    }


        //    await _repo.ProcessClaimAsync(claim);
        //    return _mapper.Map<ClaimResponse>(claim);

        //}



        public async Task<ClaimsEngine.Core.Entities.Claim> MapToClaimEntity(ClaimRequest request)
        {
            var primaryProvider = await _providerRepository.GetByExternalIdAsync(request.Provider.ProviderId);
            var billingProvide = await _providerRepository.GetByExternalIdAsync(request.BillingProvider.ProviderId);
            var referringProvider = await _providerRepository.GetByExternalIdAsync(request.ReferringProvider.ProviderId);

            var claim = new ClaimsEngine.Core.Entities.Claim
            {
                // ---------------------------------------------------------------
                // 🔹 System & Source Metadata
                // ---------------------------------------------------------------

                Id = Guid.NewGuid(),
                BusinessKey = request.BusinessKey,
                SourceSystem = request.SourceSystem,
                SubmissionType = request.SubmissionType,
                Currency = request.Currency,

                // ---------------------------------------------------------------
                // 🔹 Claim Identification & Classification
                // ---------------------------------------------------------------

                ExternalClaimID = request.ClaimId,
                ClaimType = request.ClaimType,


                // ---------------------------------------------------------------
                // 🔹 Service Information
                // ---------------------------------------------------------------

                DRGCode = request.DRGCode,
                PriorAuthNumber = request.PriorAuthNumber,
                DateOfAdmission = request.DateOfAdmission,
                DateOfDischarge = request.DateOfDischarge,

                // ---------------------------------------------------------------
                // 🔹 Financial Information
                // ---------------------------------------------------------------

                SubmissionDate = request.SubmissionDate,
                TotalCharge = request.TotalCharge,
                ClaimedAmount = request.ClaimedAmount,
                AllowedAmount = request.AllowedAmount,
                NetPayableAmount = request.NetPayableAmount,
                ClaimStatus = request.ClaimStatus,
                PaymentStatus = request.PaymentStatus,

                // ---------------------------------------------------------------
                // 🔹 Custom / Dynamic Attributes
                // ---------------------------------------------------------------
                // For storing additional non-schema data (JSON serialized)
                CustomAttributes = request.CustomAttributes
            };

            claim.Patient = new Core.Entities.PatientInfo
            {
                Id = Guid.NewGuid(),
                FirstName = request.Patient?.FirstName ?? throw new ArgumentNullException(nameof(request.Patient.FirstName)),
                LastName = request.Patient?.LastName ?? throw new ArgumentNullException(nameof(request.Patient.LastName)),
                DateOfBirth = Convert.ToDateTime("2010-09-09"),
                MemberId = request.Patient?.MemberId ?? throw new ArgumentNullException(nameof(request.Patient.MemberId)),
                Gender = request.Patient?.Gender ?? throw new ArgumentNullException(nameof(request.Patient.Gender)),
                ComorbidityStatus = request.Patient?.ComorbidityStatus ?? throw new ArgumentNullException(nameof(request.Patient.ComorbidityStatus)),
                Address = request.Patient?.Address == null ? null : new Core.Entities.AddressEntity
                {
                    Id = Guid.NewGuid(),
                    Street = request.Patient.Address.Street,
                    City = request.Patient.Address.City,
                    State = request.Patient.Address.State,
                    ZipCode = request.Patient.Address.ZipCode
                }

            };



            if (billingProvide != null)
            {
                claim.BillingProvider = billingProvide;
            }
            else
            {
                claim.BillingProvider = request.BillingProvider != null ? new Core.Entities.ProviderInfoEntity
                {
                    Id = Guid.NewGuid(),
                    ProviderId = request.BillingProvider.ProviderId,
                    Name = request.BillingProvider.ProviderName,
                    Address = request.BillingProvider.Address != null ? new Core.Entities.AddressEntity
                    {
                        Id = Guid.NewGuid(),
                        Street = request.BillingProvider.Address.Street,
                        City = request.BillingProvider.Address.City,
                        State = request.BillingProvider.Address.State,
                        ZipCode = request.BillingProvider.Address.ZipCode
                    } : null
                } : null;
            }

            if (primaryProvider != null)
            {
                claim.Provider = primaryProvider;
            }
            else
            {
                claim.Provider = request.Provider != null ? new Core.Entities.ProviderInfoEntity
                {
                    Id = Guid.NewGuid(),
                    ProviderId = request.Provider.ProviderId,
                    Name = request.Provider.ProviderName,
                    ContactNumber= request.Provider.ContactNumber,
                    Email = request.Provider.Email,
                    IsInNetwork= request.Provider.IsInNetwork,
                    NPI= request.Provider.NPI,
                    CredentialingStatus = request.Provider.CredentialingStatus,
                    Specialty = request.Provider.Specialty,

                    Address = request.Provider.Address != null ? new Core.Entities.AddressEntity
                    {
                        Id = Guid.NewGuid(),
                        Street = request.Provider.Address.Street,
                        City = request.Provider.Address.City,
                        State = request.Provider.Address.State,
                        ZipCode = request.Provider.Address.ZipCode,

                    } : null
                } : null;
            }

            if (referringProvider != null)
            {
                claim.ReferringProvider = referringProvider;
            }
            else
            {
                claim.ReferringProvider = request.ReferringProvider != null ? new Core.Entities.ProviderInfoEntity
                {
                    Id = Guid.NewGuid(),
                    ProviderId = request.ReferringProvider.ProviderId,
                    Name = request.ReferringProvider.ProviderName,
                    Address = request.ReferringProvider.Address != null ? new Core.Entities.AddressEntity
                    {
                        Id = Guid.NewGuid(),
                        Street = request.ReferringProvider.Address.Street,
                        City = request.ReferringProvider.Address.City,
                        State = request.ReferringProvider.Address.State,
                        ZipCode = request.ReferringProvider.Address.ZipCode
                    } : null
                } : null;
            }

            claim.ServiceLines = request.ServiceLines?.Select(sl => new Core.Entities.ServiceLine
            {
                Id = Guid.NewGuid(),
                //ClaimId = Guid.NewGuid(),
                ServiceCode = sl.ServiceCode,
                Modifiers = "NA",
                ProcedureCode = sl.ProcedureCode,
                // ServiceDate = ParseDate(sl.ServiceDate) ?? throw new InvalidOperationException("ServiceDate cannot be null"),
                ChargeAmount = sl.ChargeAmount,
                Quantity = sl.Quantity,
                AdmissionType=sl.AdmissionType,
                AllowedAmount= sl.AllowedAmount,
                BilledAmount = sl.BilledAmount,              
                BillingProviderId = sl.BillingProviderId,
                ClaimLineStatus = sl.ClaimLineStatus,
                DiagnosisCode = sl.DiagnosisCode,
                DiagnosisDescription = sl.DiagnosisDescription,
                DischargeDate=sl.DischargeDate,
                FacilityId = sl.FacilityId,
                Modifier = sl.Modifier,
                PaidAmount = sl.PaidAmount,
                PlaceOfService = sl.PlaceOfService,
                LineId=sl.LineId,
                ProcedureDescription=sl.ProcedureDescription,
                RenderingProviderId=sl.RenderingProviderId,
                ServiceDate=sl.ServiceDate,
                ServiceFromDate=sl.ServiceFromDate,
                ServiceToDate=sl.ServiceToDate,
                Units = sl.Units,
                

                DiagnosisPointers = sl.DiagnosisPointers?.Select(dp => new ServiceLineDiagnosisPointer
                {
                    Id = Guid.NewGuid(),
                    PointerValue = dp
                }).ToList()
            }).ToList();

            claim.DiagnosisCodes = request.DiagnosisCodes?.Select((code, index) => new ClaimDiagnosisCode
            {
                Id = Guid.NewGuid(),
                DiagnosisCode = code,
                Sequence = index + 1
            }).ToList();


            claim.ProcedureCodes = request.ProcedureCodes?.Select(code => new ClaimProcedureCode
            {
                Id = Guid.NewGuid(),
                ProcedureCode = code
            }).ToList();

            // Set ClaimId for ServiceLines, DiagnosisCodes, and ProcedureCodes
            if (claim.ServiceLines != null)
                foreach (var sl in claim.ServiceLines)
                    sl.ClaimId = claim.Id;
            if (claim.DiagnosisCodes != null)
                foreach (var dc in claim.DiagnosisCodes)
                    dc.ClaimId = claim.Id;
            if (claim.ProcedureCodes != null)
                foreach (var pc in claim.ProcedureCodes)
                    pc.ClaimId = claim.Id;
            return claim;
        }


        public ClaimsEngine.Core.Entities.Claim MapToClaimEntity1(ClaimRequest request)
        {
            var claim = new ClaimsEngine.Core.Entities.Claim
            {
                Id = Guid.NewGuid(),
                ExternalClaimID = request.ClaimId,
                ClaimType = request.ClaimType,
                Patient = new Core.Entities.PatientInfo
                {
                    Id = Guid.NewGuid(),
                    FirstName = request.Patient.FirstName,
                    LastName = request.Patient.LastName,
                    DateOfBirth = request.Patient.DateOfBirth,
                    MemberId = request.Patient.MemberId,
                    Gender = request.Patient.Gender,
                    ComorbidityStatus = request.Patient.ComorbidityStatus,
                    Address = new Core.Entities.AddressEntity
                    {
                        Id = Guid.NewGuid(),
                        Street = request.Patient.Address.Street,
                        City = request.Patient.Address.City,
                        State = request.Patient.Address.State,
                        ZipCode = request.Patient.Address.ZipCode
                    }
                },
                //Provider = request.Provider != null ? new Core.Entities.ProviderInfo
                //{
                //    Id = Guid.NewGuid(),
                //    ProviderIdExternal = request.Provider.ProviderId,
                //    Name = request.Provider.Name,
                //    Address = new Core.Entities.Address
                //    {
                //        Id = Guid.NewGuid(),
                //        Street = request.Provider.Address.Street,
                //        City = request.Provider.Address.City,
                //        State = request.Provider.Address.State,
                //        ZipCode = request.Provider.Address.ZipCode
                //    }
                //} : null,

                BillingProvider = request.BillingProvider != null ? new Core.Entities.ProviderInfoEntity
                {
                    Id = Guid.NewGuid(),
                    ProviderId = request.BillingProvider.ProviderId,
                    Name = request.BillingProvider.ProviderName,
                    Address = new Core.Entities.AddressEntity
                    {
                        Id = Guid.NewGuid(),
                        Street = request.BillingProvider.Address.Street,
                        City = request.BillingProvider.Address.City,
                        State = request.BillingProvider.Address.State,
                        ZipCode = request.BillingProvider.Address.ZipCode
                    }
                } : null,
                //ReferringProvider = request.ReferringProvider != null ? new Core.Entities.ProviderInfo
                //{
                //    Id = Guid.NewGuid(),
                //    ProviderIdExternal = request.ReferringProvider.ProviderId,
                //    Name = request.ReferringProvider.Name,
                //    Address = new Core.Entities.Address
                //    {
                //        Id = Guid.NewGuid(),
                //        Street = request.ReferringProvider.Address.Street,
                //        City = request.ReferringProvider.Address.City,
                //        State = request.ReferringProvider.Address.State,
                //        ZipCode = request.ReferringProvider.Address.ZipCode
                //    }
                //} : null,
                //Payer = new Core.Entities.PayerInfo
                //{
                //    Id = Guid.NewGuid(),
                //    PayerIdExternal = request.Payer.PayerId,
                //    Name = request.Payer.Name
                //},
                //ServiceLines = request.ServiceLines?.Select(sl => new Core.Entities.ServiceLine
                //{
                //    Id = Guid.NewGuid(),
                //    //ClaimId = Guid.NewGuid(), // Will be set to Claim.Id after creation
                //    ServiceCode = sl.ServiceCode, // Ensure ServiceLineCode is a property of sl
                //  //  ProcedureCode = sl.ProcedureCode, // Ensure ProcedureLineCode is a property of sl
                //  //  ServiceDate = sl.ServiceDate, // Ensure ServiceDate is a property of sl
                //  //  ChargeAmount = sl.ChargeAmount, // Ensure ChargeAmount is a property of sl
                //  //  Quantity = sl.Quantity, // Ensure Quantity is a property of sl
                //                            // Modifiers = sl.ModifierList, // Ensure ModifierList is a property of sl
                //    //DiagnosisPointers = sl.DiagnosisPointers?.Select(dp => new ServiceLineDiagnosisPointer
                //    //{
                //    //    Id = Guid.NewGuid(),
                //    //    PointerValue = dp
                //    //}).ToList()
                //}).ToList(),
                DiagnosisCodes = request.DiagnosisCodes?.Select((code, index) => new ClaimDiagnosisCode
                {
                    Id = Guid.NewGuid(),
                    DiagnosisCode = code,
                    Sequence = index + 1
                }).ToList(),
                ProcedureCodes = request.ProcedureCodes?.Select(code => new ClaimProcedureCode
                {
                    Id = Guid.NewGuid(),
                    ProcedureCode = code
                }).ToList(),
                DRGCode = request.DRGCode,
                PriorAuthNumber = request.PriorAuthNumber,
                DateOfAdmission = request.DateOfAdmission,
                DateOfDischarge = request.DateOfDischarge,
                //Accident = request.Accident != null ? new Core.Entities.AccidentDetails
                //{
                //    Id = Guid.NewGuid(),
                //    AccidentDate = request.Accident.AccidentDate,
                //    AccidentType = request.Accident.AccidentType,
                //    Description = request.Accident.Description
                //} : null,
                TotalCharge = request.TotalCharge,
                SubmissionDate = request.SubmissionDate,
                CustomAttributes = request.CustomAttributes
            };
            // Set ClaimId for ServiceLines, DiagnosisCodes, and ProcedureCodes
            //if (claim.ServiceLines != null)
            //    foreach (var sl in claim.ServiceLines)
            //        sl.ClaimId = claim.Id;
            if (claim.DiagnosisCodes != null)
                foreach (var dc in claim.DiagnosisCodes)
                    dc.ClaimId = claim.Id;
            if (claim.ProcedureCodes != null)
                foreach (var pc in claim.ProcedureCodes)
                    pc.ClaimId = claim.Id;

            return claim;
        }

        public async Task<ClaimResponse> ProcessClaimAsync(ClaimRequest claimRequest)
        {
            Claim claim = await MapToClaimEntity(claimRequest);

            // Mock rule engine and fraud detection (replace with actual implementation)
            var details = new List<AdjudicationDetail>();
            decimal approvedAmount = 0;

            //if (claim.ServiceLines != null)
            //{
            //    foreach (var sl in claim.ServiceLines)
            //    {
            //        var detail = new AdjudicationDetail
            //        {
            //            RuleId = "BIZ-001",
            //            ServiceCode = sl.ServiceCode,
            //            RuleType = "Business",
            //            RuleApplied = "EligibilityRule",
            //            Outcome = "Approved",
            //            Reason = "Covered under policy",
            //           // AdjustedAmount = sl.ChargeAmount,
            //            DRGValidation = null,
            //            Notes = "Member active on date of service"
            //        };
            //       // approvedAmount += sl.ChargeAmount;
            //        details.Add(detail);
            //    }
            //}

            // Mock DRG validation
            if (claim.ClaimType == "Inpatient" && !string.IsNullOrEmpty(claim.DRGCode))
            {
                details.Add(new AdjudicationDetail
                {
                    RuleId = "DRG-900",
                    ServiceCode = null,
                    RuleType = "DRG",
                    RuleApplied = "DRGValidationRule",
                    Outcome = "Approved",
                    Reason = $"DRG code {claim.DRGCode} matches diagnoses",
                    AdjustedAmount = 0,
                    DRGValidation = true,
                    Notes = "Validated against diagnoses and procedures"
                });
            }

            // Mock fraud detection
            var fraudInfo = new FraudDetection
            {
                FraudScore = .20,
                IsFlagged = false,
                FraudReasons = new List<string> { "High charge for DRG 470" }
            };
            // --- Validation errors ---
            var validationErrors = new List<string>();
            if (claim.DateOfDischarge < claim.DateOfAdmission)
            {
                validationErrors.Add("DateOfDischarge must be after DateOfAdmission for inpatient claims");
            }
            // --- Additional mock rules ---
            details.Add(new AdjudicationDetail
            {
                RuleId = "AUTH-301",
                ServiceCode = "93000",
                RuleType = "Business",
                RuleApplied = "PriorAuthorizationRule",
                Outcome = "Denied",
                Reason = "Prior authorization missing",
                AdjustedAmount = -50m,
                DRGValidation = null,
                Notes = "Would be approved if prior auth provided"
            });

            details.Add(new AdjudicationDetail
            {
                RuleId = "PROV-1101",
                ServiceCode = null,
                RuleType = "Business",
                RuleApplied = "ProviderCredentialingRule",
                Outcome = "Denied",
                Reason = "Rendering provider not credentialed",
                AdjustedAmount = -100m,
                DRGValidation = null,
                Notes = "Provider suspended"
            });

            details.Add(new AdjudicationDetail
            {
                RuleId = "PRICE-501",
                ServiceCode = "99223",
                RuleType = "Business",
                RuleApplied = "MaxChargeRule",
                Outcome = "Partial",
                Reason = "Charge capped to fee schedule",
                AdjustedAmount = -25m,
                DRGValidation = null,
                Notes = "Capped per contract"
            });

            await _repo.ProcessClaimAsync(claim);
            return new ClaimResponse
            {
                ClaimId = claim.ExternalClaimID,
                Status = approvedAmount > 0 ? "Partial" : "Denied",
                ApprovedAmount = approvedAmount,
                PaidAmount = approvedAmount * 0.9m, // Mock adjustment
                CalculatedDRGCode = claim.DRGCode,
                TotalAdjustedAmount = approvedAmount + details.Sum(d => d.AdjustedAmount),
                RuleSetVersion = "rules-v3.2.1",
                AuditId = $"AUD-{DateTime.UtcNow:yyyyMMdd-HHmmss}",
                CorrelationId = Guid.NewGuid().ToString(),
                Details = details,
                FraudInfo = fraudInfo,
                ValidationErrors = validationErrors,
                DenialReasons = details
            .Where(d => d.Outcome == "Denied")
            .Select(d => d.RuleApplied.ToUpperInvariant())
            .ToList(),
                Errors = new List<string>(),
                ProcessingDate = DateTime.UtcNow,
                ProcessedBy = "AdjudicationEngine-v3.2.1",
                Notes = "Mock adjudication with eligibility, DRG validation, prior auth, provider credentialing, pricing, fraud checks"
            };
        }
        private DateTime? ParseDate(object maybeDate)
        {
            if (maybeDate == null) return null;

            if (maybeDate is DateTime dt) return dt;
            if (maybeDate is DateTime nullableDateTime)
            {
                return nullableDateTime;
            }
            // if (maybeDate is DateTime ? ndt) return ndt;

            var s = maybeDate as string;
            if (string.IsNullOrWhiteSpace(s)) return null;

            if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
                return parsed;

            var formats = new[] { "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-ddTHH:mm:ss", "MM/dd/yyyy" };
            if (DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                return parsed;

            throw new FormatException($"Invalid date value: '{s}'");
        }
        // if (request == null) throw new ArgumentNullException(nameof(request));


        // // Map ClaimRequest to entities
        // var claimEntity = MapToClaimEntity(request);

        // // Process claim (rule engine and fraud detection)
        //  await _repo.ProcessClaimAsync(claimEntity);

        // //await _repo.ProcessClaimAsync(claim);

        //// var dto = _mapper.Map<ClaimResponse>(claim);

        // ClaimResponse claimResponse = new ClaimResponse();
        // return claimResponse;
        // }

        //Task IClaimService.AddAsync(ClaimCreateDto claim)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
