using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using Milliman.ClaimsEngine.Application.Interfaces;

namespace Milliman.ClaimsEngine.Apps.MainApi.Controllers
{
    [ApiController]
    [Route("api/MemberVerification")]
    public class MemberVerificationController : ControllerBase
    {
        private readonly IMemberVerificationService _service;

        public MemberVerificationController(IMemberVerificationService service)
        {
            _service = service;
        }

        [HttpPost("AddMember")]
        public async Task<IActionResult> AddMember([FromBody] MemberDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _service.AddMemberAsync(dto, ct);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return Conflict(new { Message = ex.Message }); // Duplicate error
            }
            catch (ApplicationException ex)
            {
                return StatusCode(500, new { Message = ex.Message }); // General error
            }
        }

        // Later we  add: [HttpPost("VerifyMember")] ...
    }
}
