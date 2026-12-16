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
    [Authorize]
    public class PackagesController:ControllerBase
    {
        private readonly IPackageService packageService;

        public PackagesController(IPackageService packageService)
        {
            this.packageService = packageService;
        }


        [HttpPost("CreatePackages")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] CreatePackageDto dto)
        {

            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(idClaim, out var currentUserId))
            {
                return Unauthorized(new { message = "Invalid token user identity." });
            }

            var result = await packageService.CreateAsync(dto, currentUserId);

            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "Package created successfully",
                data = result
            });

        }

        [HttpPut("EditPackages")]
        [Authorize(Roles = "SuperAdmin")] 
        public async Task<IActionResult> EditPackage(Guid id, [FromBody] UpdatePackageDto dto)
        {
            var updated = await packageService.UpdateAsync(id, dto);
            return Ok(new
            {
                message = "Package updated successfully.",
                data = updated
            });
        }

        [HttpGet("GetAllActivePackages")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetAllPackages()
        {
            var packages = await packageService.GetAllActiveAsync();
            return Ok(packages);
        }


    }
}
