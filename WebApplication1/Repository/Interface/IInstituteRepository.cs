using WebApplication1.DTO;
using WebApplication1.Models.Academic;

namespace WebApplication1.Repository.Interface
{
    public interface IInstituteRepository
    {
        Task<InstituteResponseDto> CreateAsync(Institute institute);
        Task<bool> ExistsByNameAsync(string trimmedName, Guid currentUserId);
        Task<Institute?> GetByIdAsync(Guid instituteId);
        Task<bool> ExistsByNameExcludingIdAsync(string name, Guid ownerUserId, Guid excludeId);
        Task UpdateAsync(Institute institute);
        Task<IEnumerable<Institute>> GetByOwnerTeacherIdAsync(Guid teacherUserId);
        Task<bool> HasAnyClassesAsync(Guid instituteId);
        Task ArchiveInstituteWithClassesAsync(Institute institute);

    }
}
