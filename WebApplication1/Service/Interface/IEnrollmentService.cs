using WebApplication1.DTO;
using WebApplication1.DTOs.Academic.Enrollment;

namespace WebApplication1.Service.Interface
{
    public interface IEnrollmentService
    {
        Task<EnrollmentResponseDto> CreateAsync(CreateEnrollmentDto dto,Guid studentUserId);
        Task<int> GetTotalActiveStudentsCountByTeacherAsync(Guid teacherId);
        Task<bool> ExistsByStudentAndClassAsync(Guid studentUserId, Guid classId);
        Task<IEnumerable<EnrollmentRequestItemDto>> GetPendingRequestsAsync(Guid? teacherUserId = null, Guid? classId = null);
        Task<EnrollmentRequestItemDto> ReviewEnrollmentAsync(Guid enrollmentId, ReviewEnrollmentDto dto, Guid currentUserId, bool isSuperAdmin);
    }
}
