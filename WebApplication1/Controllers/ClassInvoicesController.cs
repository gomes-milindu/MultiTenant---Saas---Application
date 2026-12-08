using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApplication1.Models.Enums;
using WebApplication1.Service.Interface;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClassInvoicesController : ControllerBase
    {
        private readonly IClassInvoiceService classInvoiceService;

        public ClassInvoicesController(IClassInvoiceService classInvoiceService)
        {
            this.classInvoiceService = classInvoiceService;
        }



        [HttpGet("student")]
        [Authorize(Roles = "Student,SuperAdmin")]
        public async Task<IActionResult> GetStudentInvoices(
        [FromQuery] Guid? studentId = null,
        [FromQuery] InvoiceStatus? status = null)
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(idClaim, out var currentUserId))
                return Unauthorized(new { message = "Invalid token user identity." });

            Guid targetStudentId;
            if (User.IsInRole("SuperAdmin"))
            {
                if (!studentId.HasValue || studentId.Value == Guid.Empty)
                    return BadRequest(new { message = "Student ID is required when viewing as SuperAdmin." });

                targetStudentId = studentId.Value;
            }
            else
            {
                targetStudentId = currentUserId;
            }

            var summary = await classInvoiceService.GetStudentFeeSummaryAsync(targetStudentId, status);
            return Ok(summary);
        }
    }
}
