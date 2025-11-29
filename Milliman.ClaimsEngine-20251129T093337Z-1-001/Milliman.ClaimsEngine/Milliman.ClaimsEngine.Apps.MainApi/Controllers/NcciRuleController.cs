using Microsoft.AspNetCore.Mvc;
using Milliman.ClaimsEngine.Application.DTOs;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using Milliman.ClaimsEngine.Application.Interfaces;

namespace Milliman.ClaimsEngine.Apps.MainApi.Controllers
{
    [ApiController]
    [Route("api/NcciRules")]
    public class NcciRuleController : ControllerBase
    {
        private readonly INcciRuleService _service;

        public NcciRuleController(INcciRuleService service)
        {
            _service = service;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] NcciRuleDTO dto, CancellationToken ct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _service.AddRuleAsync(dto, ct);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        [HttpGet("{ruleId}")]
        public async Task<IActionResult> GetByRuleId(string ruleId, CancellationToken ct)
        {
            var result = await _service.GetRuleAsync(ruleId, ct);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("Getall")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var result = await _service.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("prefix")]
        public IActionResult GetPrefix()
        {
            return Ok(new { prefix = "NCCI_HOSP_v80_2025_" });
        }

//        [HttpPut("{id}")]
//        public async Task<IActionResult> Update(int id, [FromBody] NcciRuleUpdateDto dto)
//        {
//            var result = await _service.UpdateAsync(id, dto);
//            if (result == null) return NotFound();

//            return Ok(result);
//        }

//        [HttpDelete("{id}")]
//public async Task<IActionResult> Delete(int id)
//{
//    var success = await _service.DeleteAsync(id);
//    if (!success) return NotFound();

//    return Ok(new { message = "Deleted successfully" });
//}


    }
}
