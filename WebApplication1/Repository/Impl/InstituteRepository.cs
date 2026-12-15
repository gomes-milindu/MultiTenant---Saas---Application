using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTO;
using WebApplication1.Models.Academic;
using WebApplication1.Models.Enums;
using WebApplication1.Repository.Interface;

namespace WebApplication1.Repository.Impl
{
    public class InstituteRepository : IInstituteRepository
    {

        private readonly AppDbContext _context;

        public InstituteRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<InstituteResponseDto> CreateAsync(Institute institute)
        {
            _context.Institutes.Add(institute);
            await _context.SaveChangesAsync();
            return new InstituteResponseDto
            {
                Id = institute.Id,
                Name = institute.Name,
                Description = institute.Description,
                Status = institute.Status,
                OwnerUserId = institute.OwnerUserId,
                CreatedByUserId = institute.CreatedByUserId,
                CreatedAt = institute.CreatedAt,
                UpdatedAt = institute.UpdatedAt
            };
        }

        public async Task<bool> ExistsByNameAsync(string trimmedName, Guid currentUserId)
        {
            return await _context.Institutes
                .AsNoTracking()
                .AnyAsync(i => i.Name == trimmedName && i.OwnerUserId == currentUserId);
        }



        public async Task<Institute?> GetByIdAsync(Guid instituteId)
        {
            return await _context.Institutes
                .FirstOrDefaultAsync(i => i.Id == instituteId);
        }


        public async Task<bool> ExistsByNameExcludingIdAsync(string name, Guid ownerUserId, Guid excludeId)
        {
            var trimmed = name.Trim().ToLower();
            return await _context.Institutes
                .AnyAsync(i => i.OwnerUserId == ownerUserId
                            && i.Id != excludeId
                            && i.Name.ToLower() == trimmed);
        }

        public async Task UpdateAsync(Institute institute)
        {
            _context.Institutes.Update(institute);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Institute>> GetByOwnerTeacherIdAsync(Guid teacherUserId)
        {
            return await _context.Institutes
                .Where(i => i.OwnerUserId == teacherUserId)
                .OrderByDescending(i => i.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> HasAnyClassesAsync(Guid instituteId)
        {
            return await _context.Classes
                .AnyAsync(c => c.InstituteId == instituteId && c.Status != ClassStatus.Archived);
        }

        public async Task ArchiveInstituteWithClassesAsync(Institute institute)
        {
            var now = DateTime.UtcNow;


            institute.Status = InstituteStatus.Archived;
            institute.UpdatedAt = now;
            _context.Institutes.Update(institute);


            var classesToArchive = await _context.Classes
                .Where(c => c.InstituteId == institute.Id && c.Status != ClassStatus.Archived)
                .ToListAsync();

            foreach (var cls in classesToArchive)
            {
                cls.Status = ClassStatus.Archived;
                cls.UpdatedAt = now;
            }

            await _context.SaveChangesAsync();
        }
    }
}
