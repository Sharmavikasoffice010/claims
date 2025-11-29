using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milliman.ClaimsEngine.Application.DTOs;
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsResponse;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Application.Services;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using Milliman.ClaimsEngine.Infrastructure.Repositories;
using Milliman.ClaimsEngine.Shared.Contracts.Events;

namespace Milliman.ClaimsEngine.Apps.MainApi.Controllers
{
    [ApiController]
    [Route("api/claims")]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimService _claimService ;
        private readonly IValidator<ClaimRequest> _validator;
        //private readonly ServiceBusPublisher _publisher;
        public ClaimsController(IClaimService claimService, IValidator<ClaimRequest> validator)
        {
            _claimService = claimService;
            _validator = validator;
        }

        [HttpPost("adjudicate")]
        public async Task<IActionResult> AdjudicateClaim([FromBody] ClaimRequest request)
        {
            // Validate input
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(new ClaimResponse
                {
                    ClaimId = request.ClaimId,
                    Status = "Denied",
                    ValidationErrors = validationResult.Errors.Select(e => e.ErrorMessage).ToList(),
                    Errors = new List<string>(),
                    ProcessingDate = DateTime.UtcNow
                });
            }

            try
            {
                var response = await _claimService.ProcessClaimAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ClaimResponse
                {
                    ClaimId = request.ClaimId,
                    Status = "Error",
                    ValidationErrors = new List<string>(),
                    Errors = new List<string> { $"Internal server error: {ex.Message}" },
                    ProcessingDate = DateTime.UtcNow
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClaimCreateDto dto)
        {
            // simple mapping
            var claim = new ClaimReques
            {
                Id = Guid.NewGuid(),
                ClaimReference = dto.ClaimReference,
                ClientId = "demo-client",
                MemberId = dto.MemberId,
                PolicyNumber = dto.PolicyNumber,
                ServiceDate = dto.ServiceDate,
                TotalAmount = dto.TotalAmount,
                Currency = dto.Currency,
                CreatedAt = DateTime.UtcNow,
                LineItems = dto.LineItems.Select(li => new ClaimLineItem { Id = Guid.NewGuid(), ServiceCode = li.ServiceCode, Description = li.Description, DateOfService = li.DateOfService, Amount = li.Amount, Quantity = li.Quantity }).ToList()
            };
            // idempotency check
           // var exists = await _repo.GetByClientAndReferenceAsync(claim.ClientId, claim.ClaimReference);
           // if (exists != null) return Conflict(new { message = "Duplicate claim" });
          //  await _repo.AddAsync(claim);
           // await _publisher.PublishAsync(new ClaimSubmittedEvent(claim.Id, claim.ClientId, claim.ClaimReference, DateTime.UtcNow));
            return CreatedAtAction(nameof(Get), new { id = claim.Id }, claim);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            // placeholder
            return Ok(new { id });
        }
       
    }
}
