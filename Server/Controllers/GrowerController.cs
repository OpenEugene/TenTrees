using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using OpenEug.TenTrees.Module.Grower.Services;
using OpenEug.TenTrees.Models;
using OpenEug.TenTrees.Shared;
using Oqtane.Controllers;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OpenEug.TenTrees.Module.Grower.Controllers
{
    [Route(ControllerRoutes.ApiRoute)]
    public class GrowerController : ModuleControllerBase
    {
        private readonly IGrowerService _growerService;

        public GrowerController(IGrowerService growerService, ILogManager logger, IHttpContextAccessor accessor) : base(logger, accessor)
        {
            _growerService = growerService;
        }

        [HttpPost]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<ActionResult<Models.Grower>> Post([FromBody] Models.Grower grower, int moduleId)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var added = await _growerService.AddGrowerAsync(grower, moduleId);
                if (added == null) return StatusCode(StatusCodes.Status403Forbidden);
                return Ok(added);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Create, "Grower Add Failed {Grower} {Error}", grower, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<Models.Grower>> Get(int id)
        {
            try
            {
                var grower = await _growerService.GetGrowerAsync(id);
                if (grower == null)
                {
                    return NotFound();
                }

                return Ok(grower);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Read, "Grower Get Failed {GrowerId} {Error}", id, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("all")]
        [Authorize]
        public async Task<ActionResult<List<Models.Grower>>> GetAll(int? villageId = null)
        {
            try
            {
                var growers = await _growerService.GetAllGrowersAsync(villageId);
                return Ok(growers);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Read, "Grower GetAll Failed {VillageId} {Error}", villageId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("garden-map")]
        [Authorize(Policy = PolicyNames.ViewModule, Roles = AppRoleNames.GardenMapViewers)]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<ActionResult<GardenMapData>> GetGardenMap(int moduleId, int? villageId = null, int? cohortId = null,
            int page = 1, int pageSize = GardenMapData.DefaultPageSize)
        {
            try
            {
                if (!IsAuthorizedEntityId(EntityNames.Module, moduleId))
                    return StatusCode(StatusCodes.Status403Forbidden);
                if (!ModelState.IsValid || villageId <= 0 || cohortId <= 0 || page < 1 || !GardenMapData.PageSizes.Contains(pageSize))
                    return BadRequest();

                var map = await _growerService.GetGardenMapAsync(moduleId, villageId, cohortId, page, pageSize);
                if (map == null)
                    return StatusCode(StatusCodes.Status403Forbidden);

                return Ok(map);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Read, "Grower Garden Map Failed {ModuleId} {Error}", moduleId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("garden-map/tiles")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<ActionResult<GardenMapTiles>> GetGardenMapTiles(int moduleId)
        {
            try
            {
                if (!IsAuthorizedEntityId(EntityNames.Module, moduleId))
                    return StatusCode(StatusCodes.Status403Forbidden);

                return Ok(await _growerService.GetGardenMapTilesAsync(moduleId));
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Read, "Grower Garden Map Tiles Failed {ModuleId} {Error}", moduleId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("toggle-status")]
        [Authorize]
        public async Task<ActionResult<Models.Grower>> ToggleStatus([FromBody] StatusToggleRequest request, int moduleId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var grower = await _growerService.ToggleActiveStatusAsync(request.GrowerId, moduleId);
                if (grower == null)
                {
                    return NotFound();
                }

                return Ok(grower);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Update, "Grower ToggleStatus Failed {GrowerId} {ModuleId} {Error}", request?.GrowerId, moduleId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("exit")]
        [Authorize]
        public async Task<ActionResult<Models.Grower>> RecordExit([FromBody] ProgramExitRequest request, int moduleId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var grower = await _growerService.RecordProgramExitAsync(request.GrowerId, request, moduleId);
                if (grower == null)
                {
                    return NotFound();
                }

                return Ok(grower);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Update, "Grower RecordExit Failed {GrowerId} {ModuleId} {Error}", request?.GrowerId, moduleId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("active")]
        [Authorize]
        public async Task<ActionResult<List<Models.Grower>>> GetActiveGrowers(int? villageId = null)
        {
            try
            {
                var growers = await _growerService.GetActiveGrowersAsync(villageId);
                return Ok(growers);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Read, "Grower GetActive Failed {VillageId} {Error}", villageId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("{id}/garden-location")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<ActionResult<Models.Grower>> CaptureGardenLocation(int id, [FromBody] GardenLocationCaptureRequest request, int moduleId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (request == null || request.GrowerId != id)
                {
                    return BadRequest();
                }

                var updated = await _growerService.CaptureGardenLocationAsync(id, request, moduleId);
                if (updated == null)
                {
                    return NotFound();
                }

                return Ok(updated);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.Log(LogLevel.Warning, this, LogFunction.Security, "Garden Location Capture Forbidden {GrowerId} {ModuleId} {Error}", id, moduleId, ex.Message);
                return StatusCode(StatusCodes.Status403Forbidden);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Update, "Garden Location Capture Failed {GrowerId} {ModuleId} {Error}", id, moduleId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id}/garden-location")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<IActionResult> DeleteGardenLocation(int id, int moduleId)
        {
            try
            {
                if (!IsAuthorizedEntityId(EntityNames.Module, moduleId))
                    return StatusCode(StatusCodes.Status403Forbidden);

                if (!await _growerService.DeleteGardenLocationAsync(id, moduleId))
                    return NotFound();

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.Log(LogLevel.Warning, this, LogFunction.Security, "Garden Location Delete Forbidden {GrowerId} {ModuleId} {Error}", id, moduleId, ex.Message);
                return StatusCode(StatusCodes.Status403Forbidden);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Update, "Garden Location Delete Failed {GrowerId} {ModuleId} {Error}", id, moduleId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("by-status")]
        [Authorize]
        public async Task<ActionResult<List<Models.Grower>>> GetByStatus(GrowerStatus status, int? villageId = null)
        {
            try
            {
                var growers = await _growerService.GetGrowersByStatusAsync(status, villageId);
                return Ok(growers);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Read, "Grower GetByStatus Failed {Status} {VillageId} {Error}", status, villageId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("status-summary")]
        [Authorize]
        public async Task<ActionResult<GrowerStatusSummary>> GetStatusSummary(int? villageId = null)
        {
            try
            {
                var summary = await _growerService.GetStatusSummaryAsync(villageId);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Read, "Grower StatusSummary Failed {VillageId} {Error}", villageId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<Models.Grower>> Put(int id, [FromBody] Models.Grower grower, int moduleId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (grower == null || grower.GrowerId != id)
                {
                    return BadRequest();
                }

                var updated = await _growerService.UpdateGrowerAsync(grower, moduleId);
                if (updated == null)
                {
                    return NotFound();
                }

                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Update, "Grower Update Failed {GrowerId} {ModuleId} {Error}", id, moduleId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{id}/edit-with-location")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<ActionResult<Models.Grower>> PutWithLocation(int id, [FromBody] GrowerEditWithLocationRequest request, int moduleId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (request?.Grower?.GrowerId != id || request?.Location?.GrowerId != id)
                return BadRequest();

            try
            {
                var updated = await _growerService.UpdateGrowerAsync(request.Grower, moduleId, request.Location);
                return updated == null ? NotFound() : Ok(updated);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.Log(LogLevel.Warning, this, LogFunction.Security, "Grower Update With Location Forbidden {GrowerId} {ModuleId} {Error}", id, moduleId, ex.Message);
                return StatusCode(StatusCodes.Status403Forbidden);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Update, "Grower Update With Location Failed {GrowerId} {ModuleId} {Error}", id, moduleId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id, int moduleId)
        {
            try
            {
                var grower = await _growerService.GetGrowerAsync(id);
                if (grower == null)
                {
                    return NotFound();
                }

                await _growerService.DeleteGrowerAsync(id, moduleId);
                _logger.Log(LogLevel.Information, this, LogFunction.Delete, "Grower Deleted {GrowerId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Delete, "Grower Delete Failed {GrowerId} {ModuleId} {Error}", id, moduleId, ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
