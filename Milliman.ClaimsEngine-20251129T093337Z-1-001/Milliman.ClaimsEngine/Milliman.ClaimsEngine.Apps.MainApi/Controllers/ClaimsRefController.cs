using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milliman.ClaimsEngine.Application.DTOs;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Application.Services;

namespace Milliman.ClaimsEngine.Apps.MainApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimsRefController : Controller
    {
        private readonly IClaimsRefService _claimsRefService;
        private readonly ILogger<ClaimsRefController> _logger;
        private readonly IRuleListService _ruleListService;
        private readonly INcciRuleService _ncciService;
        private readonly IProcedureMasterService _procedureService;
        private readonly IDiagnosisMasterService _service;
        public ClaimsRefController(IClaimsRefService claimsRefService, IRuleListService ruleListService, INcciRuleService ncciRuleService, IProcedureMasterService procedureService, IDiagnosisMasterService service, ILogger<ClaimsRefController> logger)
        {
            _claimsRefService = claimsRefService;
            _ruleListService = ruleListService;
            _ncciService = ncciRuleService;
            _logger = logger;
            _procedureService = procedureService;
            _service = service;

        }


        #region [RuleCategoryMaster]
        // ---------------------------------------------------------
        // GET: Get All Categories
        // ---------------------------------------------------------
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync(CancellationToken ct = default)
        {
            var result = await _claimsRefService.GetAllAsync(ct);
            return Ok(result);
        }

        // ---------------------------------------------------------
        // GET: Get By Id
        // ---------------------------------------------------------
        [HttpGet("Get/{id:int}")]
        public async Task<IActionResult> GetByIdAsync(string categoryCode, CancellationToken ct = default)
        {
            var item = await _claimsRefService.GetByIdAsync(categoryCode, ct);

            if (item == null)
                return NotFound($"Category with ID {categoryCode} not found.");

            return Ok(item);
        }

        // ---------------------------------------------------------
        // POST: Create Category
        // ---------------------------------------------------------
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] CategoryDTO dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check duplicate CategoryCode
            var isDuplicate = await _claimsRefService.ExistsByCategoryCodeAsync(dto.CategoryCode, ct);
            if (isDuplicate)
                return Conflict(new { message = "Category Code already exists." });

            // Create category
            var createdCategory = await _claimsRefService.AddAsync(dto, ct);

            // Return simple 200 response with message + data
            return Ok(new
            {
                message = "Category created successfully.",
                data = createdCategory
            });
        }


        // ---------------------------------------------------------
        // PUT: Update Category
        // ---------------------------------------------------------
        [HttpPut("Update/{id:int}")]
        public async Task<IActionResult> UpdateAsync(string categoryCode, [FromBody] CategoryDTO dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await _claimsRefService.UpdateAsync(categoryCode, dto);

            if (updated == null)
                return NotFound($"Category with ID {categoryCode} not found.");

            return Ok(updated);
        }

        // ---------------------------------------------------------
        // DELETE: Delete Category
        // ---------------------------------------------------------
        [HttpDelete("Delete")]
        public async Task<IActionResult> DeleteAsync(string categoryCode)
        {
            var deleted = await _claimsRefService.DeleteAsync(categoryCode);

            if (!deleted)
                return NotFound($"Category with ID {categoryCode} not found.");

            return Ok(new { Message = "Category deleted successfully." });
        }

        #endregion




        #region  Rules_master

        //[HttpPost("Rules/Create")]
        //public async Task<IActionResult> CreateRuleAsync([FromBody] RuleListMasterDTO dto, CancellationToken ct = default)
        //{
        //    if (!ModelState.IsValid) return BadRequest(ModelState);


        //    var exists = await _ruleListService.ExistsByRuleCodeAsync(dto.CategoryCode, dto.Rule_Code, ct);
        //    if (exists) return Conflict(new { message = "Rule Code already exists in this category." });

        //    var created = await _ruleListService.AddAsync(dto, ct);
        //    return Ok(new { message = "Rule created successfully.", data = created });
        //}
        [HttpPost("Rules/Create")]
        public async Task<IActionResult> CreateRuleAsync([FromBody] RuleListMasterDTO dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // CHECK 1: Duplicate rule WITHIN category
                var exists = await _ruleListService.ExistsByRuleCodeAsync(dto.CategoryCode, dto.Rule_Code, ct);

                if (exists)
                    return Conflict(new { message = "Rule Code already exists in this category." });

                // CREATE
                var created = await _ruleListService.AddAsync(dto, ct);

                return Ok(new { message = "Rule created successfully.", data = created });
            }
            catch (DbUpdateException ex)
            {
                string inner = ex.InnerException?.Message ?? "";

                // CHECK 2: If CategoryCode does NOT exist (FK violation)
                if (inner.Contains("FOREIGN KEY"))
                {
                    return BadRequest(new
                    {
                        message = "Invalid CategoryCode, does not exist in master table."
                    });
                }

                // CHECK 3: Primary Key violation (duplicate Rule_Code)
                if (inner.Contains("PRIMARY KEY") || inner.Contains("duplicate"))
                {
                    return Conflict(new
                    {
                        message = "Rule Code must be unique. This Rule_Code already exists."
                    });
                }

                // DEFAULT SQL ERROR
                return StatusCode(500, new
                {
                    message = "Database error occurred.",
                    error = inner
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Unexpected error occurred.",
                    error = ex.Message
                });
            }
        }




        [HttpGet("Rules/GetAll")]
        public async Task<IActionResult> GetAllRulesAsync(CancellationToken ct = default)
        {
            var result = await _ruleListService.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("Rules/{ruleCode}")]
        public async Task<IActionResult> GetRuleByCode(string ruleCode)
        {
            var rule = await _ruleListService.GetByRuleCodeAsync(ruleCode);
            if (rule == null) return NotFound();

            return Ok(rule);
        }


        //[HttpPut("Rules/{ruleCode}")]
        //public async Task<IActionResult> UpdateRuleAsync(string ruleCode, [FromBody] RuleListMasterDTO dto)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var updated = await _ruleListService.UpdateAsync(ruleCode, dto);

        //    if (updated == null)
        //        return NotFound(new { message = "Rule not found" });

        //    return Ok(new { message = "Rule updated successfully", data = updated });
        //}

        [HttpPut("Rules/{ruleCode}")]
        public async Task<IActionResult> UpdateRuleAsync(string ruleCode, [FromBody] RuleListMasterDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _ruleListService.UpdateAsync(ruleCode, dto);

                if (updated == null)
                    return NotFound(new { message = "Rule not found." });

                return Ok(new { message = "Rule updated successfully.", data = updated });
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("FOREIGN KEY") == true)
                {
                    return BadRequest(new
                    {
                        message = "Invalid CategoryCode, does not exist in master table."
                    });
                }

                return StatusCode(500, new { message = "Database error occurred.", error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Unexpected error occurred.", error = ex.Message });
            }
        }


        [HttpDelete("Rules/{ruleCode}")]
        public async Task<IActionResult> DeleteRuleAsync(string ruleCode)
        {
            var isDeleted = await _ruleListService.DeleteAsync(ruleCode);

            if (!isDeleted)
                return NotFound(new { message = "Rule not found" });

            return Ok(new { message = "Rule deleted successfully" });
        }


        #endregion


        #region NccI_Procedure_Master

        [HttpPost("Ncci/Add")]
        public async Task<IActionResult> AddNcciRule([FromBody] NcciRuleDTO dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var created = await _ncciService.AddRuleAsync(dto, ct);
                return Ok(new { message = "NCCI rule created successfully", data = created });
            }
            catch (ArgumentException ex)
            {
                // duplicate rule id
                return Conflict(new { message = ex.Message });
            }
            catch (DbUpdateException dbex)
            {
                return StatusCode(500, new { message = "Database error occurred.", error = dbex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Unexpected error occurred.", error = ex.Message });
            }
        }

        [HttpGet("NCCI/GetAll")]
        public async Task<IActionResult> GetAllNcci(CancellationToken ct)
        {
            return Ok(await _ncciService.GetAllAsync(ct));
        }

        [HttpGet("NCCI/{ruleId}")]
        public async Task<IActionResult> GetNcciRule(string ruleId, CancellationToken ct)
        {
            var rule = await _ncciService.GetRuleAsync(ruleId, ct);
            return rule == null ? NotFound() : Ok(rule);
        }

        [HttpPut("Ncci/{ruleId}")]
        public async Task<IActionResult> UpdateNcci(string ruleId, [FromBody] NcciRuleDTO dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _ncciService.UpdateAsync(ruleId, dto, ct);

            if (updated == null)
                return NotFound(new { message = "Rule not found." });

            return Ok(new { message = "NCCI rule updated successfully", data = updated });
        }

        [HttpDelete("Ncci/{ruleId}")]
        public async Task<IActionResult> DeleteNcci(string ruleId, CancellationToken ct = default)
        {
            var ok = await _ncciService.DeleteAsync(ruleId, ct);

            if (!ok)
                return NotFound(new { message = "Rule not found." });

            return Ok(new { message = "Deleted successfully" });
        }

        #endregion

        #region PROCEDURE_MASTER 


        [HttpPost("Procedure/Add")]
        public async Task<IActionResult> CreateProcedure([FromBody] ProcedureMasterDTO dto)
        {
            try
            {
                var result = await _procedureService.AddAsync(dto);
                return Ok(new
                {
                    success = true,
                    message = "Procedure added successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = $"Error adding procedure: {ex.Message}"
                });
            }
        }

        [HttpGet("Procedure/GetAll")]
        public async Task<IActionResult> GetProcedures(CancellationToken ct)
        {
            var data = await _procedureService.GetAllAsync(ct);

            return Ok(new
            {
                success = true,
                message = data.Any() ? "Procedures fetched successfully" : "No procedures found",
                data
            });
        }

        [HttpGet("Procedure/{id:int}")]
        public async Task<IActionResult> GetProcedure(int id)
        {
            var data = await _procedureService.GetByIdAsync(id);

            if (data == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Procedure not found"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Procedure fetched successfully",
                data
            });
        }

        [HttpPut("Procedure/{id:int}")]
        public async Task<IActionResult> UpdateProcedure(int id, [FromBody] ProcedureMasterDTO dto)
        {
            var updated = await _procedureService.UpdateAsync(id, dto);

            if (updated == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Procedure not found to update"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Procedure updated successfully",
                data = updated
            });
        }

        [HttpDelete("Procedure/{id:int}")]
        public async Task<IActionResult> DeleteProcedure(int id)
        {
            var deleted = await _procedureService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Procedure not found to delete"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Procedure deleted successfully"
            });
        }


        #endregion


        #region Diagnosis_Master

        [HttpPost("diagnosis/Add")]
        public async Task<IActionResult> Add([FromBody] DiagnosisMasterDTO dto)
        {
            try
            {
                var result = await _service.AddAsync(dto);
                return Ok(new { success = true, message = "Diagnosis added", data = result });
            }
            catch (Exception ex)
            {
                return Conflict(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("diagnosis/GetAll")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var data = await _service.GetAllAsync(ct);
            return Ok(new { success = true, message = "Data fetched", data });
        }

        [HttpGet("diagnosis/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _service.GetByIdAsync(id);
            return data == null
                ? NotFound(new { success = false, message = "Diagnosis not found" })
                : Ok(new { success = true, message = "Diagnosis fetched", data });
        }

        [HttpPut("diagnosis/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] DiagnosisMasterDTO dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            return updated == null
                ? NotFound(new { success = false, message = "Diagnosis not found" })
                : Ok(new { success = true, message = "Diagnosis updated", data = updated });
        }

        [HttpDelete("diagnosis/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted
                ? Ok(new { success = true, message = "Diagnosis deleted" })
                : NotFound(new { success = false, message = "Diagnosis not found" });
        }

        #endregion
    }
}
