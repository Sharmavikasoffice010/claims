using Microsoft.AspNetCore.Mvc;
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using Milliman.ClaimsEngine.Application.Interfaces;

namespace Milliman.ClaimsEngine.Apps.MainApi.Controllers
{
    [ApiController]
    [Route("api/Providers")]
    public class ProvidersController : ControllerBase
    {
        private readonly IProviderService _service;
        private readonly ILogger<ProvidersController> _logger;

        public ProvidersController(IProviderService service,ILogger<ProvidersController> logger)
        {
            _service = service;
            _logger = logger;
        }


        [HttpPost]
        [Route("CreateProvider")]
        public async Task<IActionResult> Create([FromBody] ProviderInfo providerInfo, CancellationToken ct)
        {
            // Validate model first
            if (!ModelState.IsValid)
            {
                // Collect all validation errors and return as JSON
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new
                {
                    Message = "Validation failed",
                    Errors = errors
                });
            }

            try
            {
                var result = await _service.AddProviderInfo(providerInfo, ct);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                // Handles duplicate detection
                return Conflict(new { Message = ex.Message });
            }
            catch (ApplicationException ex)
            {
                // Handles general service errors
                return StatusCode(500, new { Message = ex.Message });
            }
        }


        [HttpGet("{providerId}")]
        public async Task<IActionResult> GetById(string providerId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(providerId))
                return BadRequest(new { Message = "ProviderId cannot be empty or whitespace." });

            var provider = await _service.GetByIdAsync(providerId, ct);

            if (provider == null)
                return NotFound(new { Message = $"Provider with ID '{providerId}' not found." });

            return Ok(provider);
        }

        [HttpGet("All")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var providers = await _service.GetAllAsync(ct);
            return Ok(providers);
        }

        [HttpPut]
        [Route("UpdateProvider")]
        public async Task<IActionResult> Update([FromBody] ProviderInfo dto, CancellationToken ct)
        {
            try
            {
                var updated = await _service.UpdateProviderAsync(dto, ct);
                return Ok(updated);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating provider");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("DeleteProviderById")]
        public async Task<IActionResult> Delete([FromQuery] string ProviderId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(ProviderId))
                return BadRequest(new { Message = "ProviderId cannot be empty." });

            try
            {
                await _service.DeleteProviderAsync(ProviderId, ct);
                return Ok(new { Message = $"Provider '{ProviderId}' deleted successfully." });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Message = $"Provider '{ProviderId}' not found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting provider");
                return StatusCode(500, new { Message = ex.Message });
            }
        }


    }
}
