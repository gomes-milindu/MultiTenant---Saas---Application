using Microsoft.AspNetCore.Mvc;
using System.Data;
using WebApplication1.DTO;
using WebApplication1.Models.Academic;
using WebApplication1.Models.Auth;
using WebApplication1.Models.Enums;
using WebApplication1.Repository.Impl;
using WebApplication1.Repository.Interface;
using WebApplication1.Service.Interface;

namespace WebApplication1.Service.Impl
{
    public class InstituteService : IInstituteService
    {
        private readonly IInstituteRepository _instituteRepository;
        private readonly IUserRepository userRepository;

        public InstituteService(IInstituteRepository instituteRepository, IUserRepository userRepository)
        {
            _instituteRepository = instituteRepository;
            this.userRepository = userRepository;
        }

        public async Task<InstituteResponseDto> CreateAsync(CreateInstituteDto dto, Guid currentUserId)
        {
            var name = dto.Name.Trim();
            var hasTeacher = !string.IsNullOrWhiteSpace(dto.TeacherUsername);

            var creator = await userRepository.GetUserByIdAsync(currentUserId)
                ?? throw new InvalidOperationException("Current user not found.");

            var isSuperAdmin = creator.Role == UserRole.SuperAdmin;
            var isTeacher = creator.Role == UserRole.Teacher;

            if (!isSuperAdmin && !isTeacher)
                throw new InvalidOperationException("You are not allowed to create institutes.");

            
            if (isSuperAdmin && !hasTeacher)
                throw new InvalidOperationException("Super admin must provide a teacher username.");

            User owner = creator; // default
            

            if (hasTeacher)
            {
                owner = await userRepository.GetUserByUsername(dto.TeacherUsername!.Trim())
                    ?? throw new InvalidOperationException($"Teacher '{dto.TeacherUsername}' does not exist.");

                // teacher 2 logged and pass teacher -1 user name, blocking
                if (isTeacher && owner.Id != creator.Id)
                    throw new InvalidOperationException("Teachers can only create institutes for themselves.");

                
                if (owner.Role != UserRole.Teacher)
                    throw new InvalidOperationException("The specified user is not a teacher.");
            }

            if (await _instituteRepository.ExistsByNameAsync(name, owner.Id))
                throw new InvalidOperationException("This teacher already has an institute with this name.");

            var institute = new Institute
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = dto.Description?.Trim(),
                Status = InstituteStatus.Active,
                OwnerUserId = owner.Id,
                CreatedByUserId = creator.Id,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _instituteRepository.CreateAsync(institute);
            return new InstituteResponseDto
            {
                Id = created.Id,
                Name = created.Name,
                Description = created.Description,
                Status = created.Status,
                OwnerUserId = created.OwnerUserId,
                CreatedByUserId = created.CreatedByUserId,
                CreatedAt = created.CreatedAt,
                UpdatedAt = created.UpdatedAt
            };
        }


        public async Task<InstituteResponseDto> UpdateAsync(Guid instituteId, UpdateInstituteDto dto, Guid currentUserId)
        {
            var name = dto.Name.Trim();
            var hasTeacher = !string.IsNullOrWhiteSpace(dto.TeacherUsername);

            var updater = await userRepository.GetUserByIdAsync(currentUserId)
                ?? throw new InvalidOperationException("Current user not found.");

            var isSuperAdmin = updater.Role == UserRole.SuperAdmin;
            var isTeacher = updater.Role == UserRole.Teacher;

            if (!isSuperAdmin && !isTeacher)
                throw new InvalidOperationException("You are not allowed to update institutes.");

            var institute = await _instituteRepository.GetByIdAsync(instituteId)
                ?? throw new KeyNotFoundException("Institute not found.");

            if (isTeacher && institute.OwnerUserId != updater.Id)
                throw new UnauthorizedAccessException("Teachers can only edit their own institutes.");

            Guid targetOwnerId = institute.OwnerUserId;

            if (isSuperAdmin && hasTeacher)
            {
                var newOwner = await userRepository.GetUserByUsername(dto.TeacherUsername!.Trim())
                    ?? throw new InvalidOperationException($"Teacher '{dto.TeacherUsername}' does not exist.");

                if (newOwner.Role != UserRole.Teacher)
                    throw new InvalidOperationException("The specified user is not a teacher.");

                targetOwnerId = newOwner.Id;
            }

            if (await _instituteRepository.ExistsByNameExcludingIdAsync(name, targetOwnerId, instituteId))
                throw new InvalidOperationException("This teacher already has another institute with this name.");

            institute.Name = name;
            institute.Description = dto.Description?.Trim();
            institute.OwnerUserId = targetOwnerId;
            institute.UpdatedAt = DateTime.UtcNow;

            if (isSuperAdmin && dto.Status.HasValue)
            {
                institute.Status = dto.Status.Value;
            }

            await _instituteRepository.UpdateAsync(institute);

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


        public async Task<TeacherInstituteSummaryResponseDto> GetTeacherInstitutesSummaryAsync(Guid teacherUserId)
        {
            var teacher = await userRepository.GetUserByIdAsync(teacherUserId)
                ?? throw new KeyNotFoundException("Teacher not found.");

            if (teacher.Role != UserRole.Teacher)
                throw new InvalidOperationException("The specified user is not a teacher.");

            var institutes = (await _instituteRepository.GetByOwnerTeacherIdAsync(teacherUserId)).ToList();

            var instituteDtos = institutes.Select(i => new InstituteResponseDto
            {
                Id = i.Id,
                Name = i.Name,
                Description = i.Description,
                Status = i.Status,
                OwnerUserId = i.OwnerUserId,
                CreatedByUserId = i.CreatedByUserId,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt
            }).ToList();

            return new TeacherInstituteSummaryResponseDto
            {
                TeacherId = teacherUserId,
                TotalInstitutesCount = instituteDtos.Count,
                Institutes = instituteDtos
            };
        }

        public async Task<InstituteResponseDto> GetByIdAsync(Guid instituteId)
        {
            var institute = await _instituteRepository.GetByIdAsync(instituteId)  ?? throw new KeyNotFoundException($"Institute with ID '{instituteId}' was not found.");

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


        public async Task SoftDeleteAsync(Guid instituteId, Guid currentUserId)
        {
            var user = await userRepository.GetUserByIdAsync(currentUserId)
                ?? throw new InvalidOperationException("Current user not found.");

            var isSuperAdmin = user.Role == UserRole.SuperAdmin;
            var isTeacher = user.Role == UserRole.Teacher;

            if (!isSuperAdmin && !isTeacher)
                throw new InvalidOperationException("You are not allowed to delete institutes.");

            var institute = await _instituteRepository.GetByIdAsync(instituteId)
                ?? throw new KeyNotFoundException("Institute not found.");

            if (isTeacher && institute.OwnerUserId != user.Id)
                throw new UnauthorizedAccessException("Teachers can only delete their own institutes.");

            if (institute.Status == InstituteStatus.Archived)
                throw new InvalidOperationException("This institute is already archived.");

   
            if (isTeacher)
            {
         
                if (await _instituteRepository.HasAnyClassesAsync(instituteId))
                {
                    throw new InvalidOperationException(
                        "Cannot delete this institute because it still has classes assigned to it. Please archive or remove the classes first.");
                }

                institute.Status = InstituteStatus.Archived;
                institute.UpdatedAt = DateTime.UtcNow;
                await _instituteRepository.UpdateAsync(institute);
            }
            else // isSuperAdmin
            {
 
                await _instituteRepository.ArchiveInstituteWithClassesAsync(institute);
            }
        }

    }
}
