using Microsoft.AspNetCore.Http.HttpResults;
using WebApplication1.DTO;
using WebApplication1.Models.Subscriptions;
using WebApplication1.Repository.Impl;
using WebApplication1.Repository.Interface;
using WebApplication1.Service.Interface;

namespace WebApplication1.Service.Impl
{
    public class PackageService : IPackageService
    {
        public readonly IPackageRepository packageRepository;

        public PackageService(IPackageRepository packageRepository)
        {
            this.packageRepository = packageRepository;
        }


        public async Task<PackageResponseDto> CreateAsync(CreatePackageDto dto, Guid currentUserId)
        {
            var trimmedCode = dto.Code.Trim().ToUpper();

            if (await packageRepository.ExistsByCodeAsync(trimmedCode))
            {
                throw new InvalidOperationException($"A package with code '{trimmedCode}' already exists.");
            }

            var package = new Package
            {
                Id = Guid.NewGuid(),
                Code = trimmedCode,
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim(),
                Price = dto.Price,
                Currency = dto.Currency,
                DurationDays = dto.DurationDays,
                IsFree = dto.IsFree,
                MaxStudents = dto.MaxStudents,
                MaxClasses = dto.MaxClasses,
                MaxBatches = dto.MaxBatches,
                MaxRecordedLessons = dto.MaxRecordedLessons,
                IsActive = true,
                SortOrder = dto.SortOrder,
                CreatedAt = DateTime.UtcNow
            };

            var created = await packageRepository.CreateAsync(package);

            return new PackageResponseDto
            {
                Id = created.Id,
                Code = created.Code,
                Name = created.Name,
                Description = created.Description,
                Price = created.Price,
                Currency = created.Currency,
                DurationDays = created.DurationDays,
                IsFree = created.IsFree,
                MaxStudents = created.MaxStudents,
                MaxClasses = created.MaxClasses,
                MaxBatches = created.MaxBatches,
                MaxRecordedLessons = created.MaxRecordedLessons,
                IsActive = created.IsActive,
                SortOrder = created.SortOrder,
                CreatedAt = created.CreatedAt
            };
        }

        public async Task<PackageResponseDto> GetPackagesByIdAsync(Guid id)
        {
            var getpackage = await packageRepository.GetPackagesByIdAsync(id);

            if (getpackage == null)
            {
                throw new KeyNotFoundException($"Package with ID '{id}' was not found.");
            }

            return new PackageResponseDto
            {
                Id = getpackage.Id,
                Code = getpackage.Code,
                Name = getpackage.Name,
                Description = getpackage.Description,
                Price = getpackage.Price,
                Currency = getpackage.Currency,
                DurationDays = getpackage.DurationDays,
                IsFree = getpackage.IsFree,
                MaxStudents = getpackage.MaxStudents,
                MaxClasses = getpackage.MaxClasses,
                MaxBatches = getpackage.MaxBatches,
                MaxRecordedLessons = getpackage.MaxRecordedLessons,
                IsActive = getpackage.IsActive,
                SortOrder = getpackage.SortOrder,
                CreatedAt = getpackage.CreatedAt
            };
        }

        public async Task<PackageResponseDto> UpdateAsync(Guid id, UpdatePackageDto dto)
        {
            var existingPackage = await packageRepository.GetPackagesByIdAsync(id)
                ?? throw new KeyNotFoundException($"Package with ID '{id}' was not found.");

            if (!string.IsNullOrWhiteSpace(dto.Code))
            {
                var trimmedCode = dto.Code.Trim().ToUpper();
                if (await packageRepository.ExistsByCodeAsync(trimmedCode))
                    throw new InvalidOperationException($"Another package with code '{trimmedCode}' already exists.");

                existingPackage.Code = trimmedCode;
            }

            if (!string.IsNullOrWhiteSpace(dto.Name))
                existingPackage.Name = dto.Name.Trim();

            if (dto.Description != null)
                existingPackage.Description = dto.Description.Trim();

            if (dto.IsFree.HasValue)
                existingPackage.IsFree = dto.IsFree.Value;

            if (dto.Price.HasValue)
                existingPackage.Price = existingPackage.IsFree ? 0 : dto.Price.Value;

            if (!string.IsNullOrWhiteSpace(dto.Currency))
                existingPackage.Currency = dto.Currency.Trim().ToUpper();

            if (dto.DurationDays.HasValue)
                existingPackage.DurationDays = dto.DurationDays.Value;

            if (dto.MaxStudents.HasValue)
                existingPackage.MaxStudents = dto.MaxStudents.Value;

            if (dto.MaxClasses.HasValue)
                existingPackage.MaxClasses = dto.MaxClasses.Value;

            if (dto.MaxBatches.HasValue)
                existingPackage.MaxBatches = dto.MaxBatches.Value;

            if (dto.MaxRecordedLessons.HasValue)
                existingPackage.MaxRecordedLessons = dto.MaxRecordedLessons.Value;

            if (dto.IsActive.HasValue)
                existingPackage.IsActive = dto.IsActive.Value;

            if (dto.SortOrder.HasValue)
                existingPackage.SortOrder = dto.SortOrder.Value;

            await packageRepository.UpdateAsync(existingPackage);

            return new PackageResponseDto
            {
                Id = existingPackage.Id,
                Code = existingPackage.Code,
                Name = existingPackage.Name,
                Description = existingPackage.Description,
                Price = existingPackage.Price,
                Currency = existingPackage.Currency,
                DurationDays = existingPackage.DurationDays,
                IsFree = existingPackage.IsFree,
                MaxStudents = existingPackage.MaxStudents,
                MaxClasses = existingPackage.MaxClasses,
                MaxBatches = existingPackage.MaxBatches,
                MaxRecordedLessons = existingPackage.MaxRecordedLessons,
                IsActive = existingPackage.IsActive,
                SortOrder = existingPackage.SortOrder,
                CreatedAt = existingPackage.CreatedAt
            };
        }

        public async Task<IEnumerable<PackageResponseDto>> GetAllActiveAsync()
        {
            var packages = await packageRepository.GetAllActiveAsync();

            return packages.Select(p => new PackageResponseDto
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Currency = p.Currency,
                DurationDays = p.DurationDays,
                IsFree = p.IsFree,
                MaxStudents = p.MaxStudents,
                MaxClasses = p.MaxClasses,
                MaxBatches = p.MaxBatches,
                MaxRecordedLessons = p.MaxRecordedLessons,
                IsActive = p.IsActive,
                SortOrder = p.SortOrder,
                CreatedAt = p.CreatedAt
            });
        }
    }
}
