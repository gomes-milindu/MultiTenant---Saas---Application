using WebApplication1.Models.Academic;

namespace WebApplication1.Repository.Interface
{
    public interface IEnrollmentRepository
    {
        Task<Class?> GetClassForEnrollmentAsync(Guid classId);

        Task<bool> ExistsByStudentAndClassAsync(Guid studentUserId, Guid classId);

        Task<bool> HasActiveEnrollmentAsync(Guid studentUserId,Guid classId);

        Task<Enrollment> CreateAsync(Enrollment enrollment);
        Task<int> GetTotalActiveStudentsCountByTeacherAsync(Guid teacherUserId);

        Task<IEnumerable<Enrollment>> GetPendingRequestsAsync(Guid? teacherUserId = null, Guid? classId = null);

        Task<Enrollment?> GetByIdAsync(Guid id);
        Task UpdateAsync(Enrollment enrollment);

        Task<IEnumerable<Enrollment>> GetByStudentIdAsync(Guid studentUserId);

        Task<IEnumerable<Enrollment>> GetApprovedEnrollmentsByTeacherIdAsync(Guid teacherUserId, Guid? classId = null);
    }
}
