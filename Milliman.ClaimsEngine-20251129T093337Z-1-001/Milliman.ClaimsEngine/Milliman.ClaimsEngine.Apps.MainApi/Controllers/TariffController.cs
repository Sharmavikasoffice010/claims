using Microsoft.AspNetCore.Mvc;
using Milliman.ClaimsEngine.Application.DTOs.TariffDTO;
using Milliman.ClaimsEngine.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Milliman.ClaimsEngine.Application.DTOs.TariffDTO; // ← Add this
namespace Milliman.ClaimsEngine.Apps.MainApi.Controllers
{
    [ApiController]
    [Route("api/Tariff")]
    public class TariffController : ControllerBase
    {
        private readonly ITariffService _tariffService;
        private readonly ILogger<TariffController> _logger;

        public TariffController(ITariffService tariffService, ILogger<TariffController> logger)
        {
            _tariffService = tariffService;
            _logger = logger;
        }

        [HttpPost("CreateTariff")]
        public async Task<ActionResult<TariffCategoryDTO>> AddTariff([FromBody] TariffCategoryDTO tariffCategoryDTO, CancellationToken cancellationToken = default)
        {
            if (tariffCategoryDTO == null)
            {
                return BadRequest("Tariff data cannot be null.");
            }

            try
            {
                var result = await _tariffService.AddTariffAsync(tariffCategoryDTO, cancellationToken);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Duplicate tariff category detected");
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding tariff info");
                return StatusCode(500, new { message = "An unexpected error occurred while adding tariff info." });
            }
        }

        [HttpPut("UpdateTariff/{id}")]
        public async Task<ActionResult<TariffCategoryDTO>> UpdateTariff(int id, [FromBody] TariffCategoryDTO tariffCategoryDTO, CancellationToken cancellationToken = default)
        {
            if (tariffCategoryDTO == null)
            {
                return BadRequest("Tariff data cannot be null.");
            }

            try
            {
                var result = await _tariffService.UpdateTariffAsync(id, tariffCategoryDTO, cancellationToken);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Tariff not found");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating tariff info");
                return StatusCode(500, new { message = "An unexpected error occurred while updating tariff info." });
            }
        }

        [HttpDelete("DeleteTariff/{id}")]
        public async Task<ActionResult> DeleteTariff(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                await _tariffService.DeleteTariffAsync(id, cancellationToken);
                return Ok(new { message = "Tariff deleted successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Tariff not found");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting tariff info");
                return StatusCode(500, new { message = "An unexpected error occurred while deleting tariff info." });
            }
        }

        [HttpGet("GetTariff/{id}")]
        public async Task<ActionResult<TariffCategoryDTO>> GetTariffById(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _tariffService.GetTariffByIdAsync(id, cancellationToken);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Tariff not found");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tariff info");
                return StatusCode(500, new { message = "An unexpected error occurred while getting tariff info." });
            }
        }

        [HttpGet("GetAllTariffs")]
        public async Task<ActionResult<IEnumerable<TariffCategoryDTO>>> GetAllTariffs(CancellationToken cancellationToken = default)
        {
            try
            {
                var results = await _tariffService.GetAllTariffsAsync(cancellationToken);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all tariffs");
                return StatusCode(500, new { message = "An unexpected error occurred while getting all tariffs." });
            }
        }

        [HttpPost("AddTariffMasterToCategory/{categoryId}")]
        public async Task<ActionResult<TariffMasterDTO>> AddTariffMasterToCategory(int categoryId, [FromBody] TariffMasterCreateDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _tariffService.AddTariffMasterAsync(categoryId, dto, cancellationToken);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Category not found");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding tariff master");
                return StatusCode(500, new { message = "An error occurred while adding tariff master." });
            }
        }

       

        [HttpDelete("DeleteTariffMaster/{tariffMasterId}")]
        public async Task<ActionResult> DeleteTariffMaster(int tariffMasterId, CancellationToken cancellationToken = default)
        {
            try
            {
                await _tariffService.DeleteTariffMasterAsync(tariffMasterId, cancellationToken);
                return Ok(new { message = "Procedure deleted successfully along with rate and override." });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "TariffMaster not found");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting tariff master");
                return StatusCode(500, new { message = "An error occurred while deleting procedure." });
            }
        }
        [HttpPut("UpdateTariffMaster/{tariffMasterId}")]
        public async Task<ActionResult<TariffMasterDTO>> UpdateTariffMaster(int tariffMasterId,[FromBody] TariffMasterUpdateDto dto,CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _tariffService.UpdateTariffMasterAsync(tariffMasterId, dto, cancellationToken);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "TariffMaster not found");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating tariff master");
                return StatusCode(500, new { message = "An error occurred while updating procedure." });
            }
        }
    }
}