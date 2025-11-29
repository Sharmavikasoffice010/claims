using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Application.DTOs;   // your DTO namespace
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Application.Services; // IClientService

namespace Milliman.ClaimsEngine.Apps.MainApi.Controllers
{
    [ApiController]
    [Route("api/admin/clients")]
    public class AdminClientsController : ControllerBase
    {

        private readonly IClientService _clientService;
        private readonly ILogger<AdminClientsController> _logger;
        public AdminClientsController(IClientService clientService, ILogger<AdminClientsController> logger)
        {
            _clientService = clientService ?? throw new ArgumentNullException(nameof(clientService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
       // POST /api/admin/clients
        [HttpPost]
        [ProducesResponseType(typeof(ClientDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] ClientDto input, CancellationToken cancellationToken)
        {
            if (input == null) return BadRequest(new { message = "Request body is required." });

            try
            {
                var created = await _clientService.CreateAsync(input);
                // Use nameof(GetById) so CreatedAtAction resolves properly
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Create client failed due to business rule.");
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create client failed.");
                return StatusCode(500, new { message = "An unexpected error occurred." });
            }
        }

        // GET /api/admin/clients/{id}
        [HttpGet("{id:guid}", Name = "GetClientById")]
        [ProducesResponseType(typeof(ClientDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var client = await _clientService.GetByIdAsync(id);
            if (client == null) return NotFound(new { message = "Client not found." });
            return Ok(client);
        }

        // GET /api/admin/clients?page=1&pageSize=25&filter=acme
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<ClientDto>), 200)]
        public async Task<IActionResult> GetList([FromQuery] int page = 1, [FromQuery] int pageSize = 25, [FromQuery] string? filter = null, CancellationToken cancellationToken = default)
        {
            var list = await _clientService.GetListAsync(page, pageSize, filter);
            return Ok(list);
        }

        // PUT /api/admin/clients/{id}
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ClientDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(Guid id, [FromBody] ClientDto input, CancellationToken cancellationToken)
        {
            if (input == null) return BadRequest(new { message = "Request body is required." });
            try
            {
                var updated = await _clientService.UpdateAsync(id, input);
                return Ok(updated);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Client not found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update client failed.");
                return StatusCode(500, new { message = "An unexpected error occurred." });
            }
        }

        // DELETE /api/admin/clients/{id}
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                await _clientService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Client not found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete client failed.");
                return StatusCode(500, new { message = "An unexpected error occurred." });
            }
        }

        //// POST /api/admin/clients/{id}/provision?force=true
        //[HttpPost("{id:guid}/provision")]
        //[ProducesResponseType(typeof(ProvisionJobDto), 202)]
        //[ProducesResponseType(404)]
        //public async Task<IActionResult> Provision(Guid id, [FromQuery] bool force = false, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        // Fire-and-return job metadata (could be synchronous depending on implementation)
        //        var job = await _clientService.ProvisionToApimAsync(id, force);
        //        // If job.Status == "Queued" or similar, return 202 Accepted
        //        return Accepted(new { job.JobId, job.Status, job.Message });
        //    }
        //    catch (KeyNotFoundException)
        //    {
        //        return NotFound(new { message = "Client not found." });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Provision to APIM failed for client {ClientId}", id);
        //        return StatusCode(500, new { message = "Failed to provision client to APIM." });
        //    }
        //}

        //// POST /api/admin/clients/{id}/preview-policy
        //[HttpPost("{id:guid}/preview-policy")]
        //[ProducesResponseType(typeof(string), 200)]
        //[ProducesResponseType(404)]
        //public async Task<IActionResult> PreviewPolicy(Guid id, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var xml = await _clientService.PreviewPolicyAsync(id);
        //        return Ok(new { policyXml = xml });
        //    }
        //    catch (KeyNotFoundException)
        //    {
        //        return NotFound(new { message = "Client not found." });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Preview policy failed for client {ClientId}", id);
        //        return StatusCode(500, new { message = "Failed to generate policy preview." });
        //    }
        //}
    }
}
