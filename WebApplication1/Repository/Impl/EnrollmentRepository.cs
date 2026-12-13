using WebApplication1.Data;
using WebApplication1.Models.Academic;
using WebApplication1.Models.Enums;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Repository.Interface;

namespace WebApplication1.Repository.Impl
{
    public class EnrollmentRepository:IEnrollmentRepository
    {
        private readonly AppDbContext _context;

        public EnrollmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Class?> GetClassForEnrollmentAsync(Guid classId)
        {
            return await _context.Classes
                .Include(c => c.Batch)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == classId);
        }

        

        public async Task<bool> HasActiveEnrollmentAsync(Guid studentUserId,Guid classId)
        {
            return await _context.Enrollments
                .AnyAsync(e =>
                    e.StudentUserId == studentUserId &&
                    e.ClassId == classId &&
                    (e.Status == EnrollmentStatus.Pending ||
                     e.Status == EnrollmentStatus.Approved));
        }

        public async Task<Enrollment> CreateAsync(Enrollment enrollment)
        {
            await _context.Enrollments.AddAsync(enrollment);

            await _context.SaveChangesAsync();

            return enrollment;
        }

        public async Task<int> GetTotalActiveStudentsCountByTeacherAsync(Guid teacherUserId)
        {
            return await _context.Enrollments
            .Include(e => e.Class)
            .Where(e => e.Class.TeacherUserId == teacherUserId && e.Status == EnrollmentStatus.Approved)
            .CountAsync();
        }

        public async Task<bool> ExistsByStudentAndClassAsync(Guid studentUserId, Guid classId)
        {
            return await _context.Enrollments
                .AnyAsync(e => e.StudentUserId == studentUserId && e.ClassId == classId);
        }

        public async Task<IEnumerable<Enrollment>> GetPendingRequestsAsync(Guid? teacherUserId = null, Guid? classId = null)
        {
            var query = _context.Enrollments.Include(e => e.Student).ThenInclude(u => u.Profile).Include(e => e.Class)
                    .ThenInclude(c => c.Subject).Include(e => e.Class).ThenInclude(c => c.Batch).Include(e => e.Class)
                    .ThenInclude(c => c.Institute).Include(e => e.Class).ThenInclude(c => c.Teacher).Where(e => e.Status == EnrollmentStatus.Pending);

            if (teacherUserId.HasValue && teacherUserId.Value != Guid.Empty)
            {
                query = query.Where(e => e.Class.TeacherUserId == teacherUserId.Value);
            }

            if (classId.HasValue && classId.Value != Guid.Empty)
            {
                query = query.Where(e => e.ClassId == classId.Value);
            }

            return await query
                .OrderByDescending(e => e.RequestedAt)
                .AsNoTracking()
                .ToListAsync();
        }


        public async Task<Enrollment?> GetByIdAsync(Guid id)
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                    .ThenInclude(u => u.Profile)
                .Include(e => e.Class)
                    .ThenInclude(c => c.Subject)
                .Include(e => e.Class)
                    .ThenInclude(c => c.Batch)
                .Include(e => e.Class)
                    .ThenInclude(c => c.Institute)
                .Include(e => e.Class)
                    .ThenInclude(c => c.Teacher)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task UpdateAsync(Enrollment enrollment)
        {
            _context.Enrollments.Update(enrollment);
            await _context.SaveChangesAsync();
        }


        public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(Guid studentUserId)
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                    .ThenInclude(u => u.Profile)
                .Include(e => e.Class)
                    .ThenInclude(c => c.Subject)
                .Include(e => e.Class)
                    .ThenInclude(c => c.Batch)
                .Include(e => e.Class)
                    .ThenInclude(c => c.Institute)
                .Where(e => e.StudentUserId == studentUserId)
                .OrderByDescending(e => e.RequestedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Enrollment>> GetApprovedEnrollmentsByTeacherIdAsync(Guid teacherUserId, Guid? classId = null)
        {
            var query = _context.Enrollments
                .Where(e => e.Class.TeacherUserId == teacherUserId && e.Status == EnrollmentStatus.Approved);

            if (classId.HasValue && classId.Value != Guid.Empty)
                query = query.Where(e => e.ClassId == classId.Value);

            return await query.AsNoTracking().ToListAsync();
        }
    }
}
