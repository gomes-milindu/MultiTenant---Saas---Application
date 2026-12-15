using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTO;

namespace WebApplication1.Service.Interface
{
    public interface IInstituteService
    {
        Task<InstituteResponseDto> CreateAsync(CreateInstituteDto dto, Guid currentUserId);
        Task<InstituteResponseDto> UpdateAsync(Guid instituteId, UpdateInstituteDto dto, Guid currentUserId);
        Task<TeacherInstituteSummaryResponseDto> GetTeacherInstitutesSummaryAsync(Guid teacherUserId);
        Task<InstituteResponseDto> GetByIdAsync(Guid instituteId);
        Task SoftDeleteAsync(Guid instituteId, Guid currentUserId);
    }
}

