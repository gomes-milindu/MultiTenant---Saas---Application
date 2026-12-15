using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApplication1.DTO;
using WebApplication1.Service.Impl;
using WebApplication1.Service.Interface;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstitutesController : ControllerBase
    {
        private readonly IInstituteService _instituteService;

        public InstitutesController(IInstituteService instituteService)
        {
            _instituteService = instituteService;
        }

        
        [HttpPost("createInstitute")]
        public async Task<IActionResult> Create([FromBody] CreateInstituteDto dto)
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(idClaim, out var currentUserId))
            {
                return Unauthorized(new { message = "Invalid token user identity." });
            }

            var result = await _instituteService.CreateAsync(dto, currentUserId);
            return Ok(new
            {
                message = "Institute created successfully",
                data = result
            });

        }

        [HttpPut("UpdateInstitute")]
        [Authorize(Roles = "Teacher,SuperAdmin")]
        public async Task<IActionResult> UpdateInstitute(Guid instituteId, [FromBody] UpdateInstituteDto dto)
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(idClaim, out var currentUserId))
            {
                return Unauthorized(new { message = "Invalid token user identity." });
            }

            var result = await _instituteService.UpdateAsync(instituteId, dto, currentUserId);
            return Ok(new
            {
                message = "Institute updated successfully.",
                data = result
            });
        }


        [HttpGet("GetMyInstitute")]
        [Authorize(Roles = "Teacher,SuperAdmin")]
        public async Task<IActionResult> GetTeacherInstitutes([FromQuery] Guid? teacherId = null)
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(idClaim, out var currentUserId))
            {
                return Unauthorized(new { message = "Invalid token user identity." });
            }

            Guid targetTeacherId;
            if (User.IsInRole("SuperAdmin"))
            {
                if (!teacherId.HasValue || teacherId.Value == Guid.Empty)
                {
                    return BadRequest(new { message = "Teacher ID is required when viewing as SuperAdmin." });
                }
                targetTeacherId = teacherId.Value;
            }
            else
            {
                targetTeacherId = currentUserId;
            }

            var result = await _instituteService.GetTeacherInstitutesSummaryAsync(targetTeacherId);
            return Ok(result);
        }


        [HttpGet("SerchInstituteById")]
        [Authorize(Roles = "Teacher,SuperAdmin")]
        public async Task<IActionResult> GetInstituteById(Guid instituteId)
        {
            var result = await _instituteService.GetByIdAsync(instituteId);
            return Ok(result);
        }


        [HttpDelete("deleteInstitute/{instituteId:guid}")]
        [Authorize(Roles = "Teacher,SuperAdmin")]
        public async Task<IActionResult> DeleteInstitute(Guid instituteId)
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(idClaim, out var currentUserId))
            {
                return Unauthorized(new { message = "Invalid token user identity." });
            }

            await _instituteService.SoftDeleteAsync(instituteId, currentUserId);
            return Ok(new { message = "Institute archived successfully." });
        }
    }
}
