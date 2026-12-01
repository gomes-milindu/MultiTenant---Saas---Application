using WebApplication1.DTOs.Academic.Enrollment;
using WebApplication1.Models.Academic;

namespace WebApplication1.Extensions;

public static class EnrollmentMappingExtensions
{
    public static EnrollmentRequestItemDto ToRequestItemDto(this Enrollment e)
    {
        var fullName = e.Student?.Profile != null
            ? $"{e.Student.Profile.FirstName} {e.Student.Profile.LastName}".Trim()
            : string.Empty;

        return new EnrollmentRequestItemDto
        {
            EnrollmentId = e.Id,
            StudentUserId = e.StudentUserId,
            StudentName = !string.IsNullOrWhiteSpace(fullName)
                ? fullName
                : (e.Student?.Username ?? string.Empty),
            StudentUsername = e.Student?.Username ?? string.Empty,
            StudentEmail = e.Student?.Profile?.Email,
            StudentPhoneNumber = e.Student?.Profile?.PhoneNumber,
            ClassId = e.ClassId,
            ClassTitle = e.Class?.Title ?? string.Empty,
            TeacherUserId = e.Class?.TeacherUserId ?? Guid.Empty,
            TeacherUsername = e.Class?.Teacher?.Username ?? string.Empty,
            SubjectName = e.Class?.Subject?.Name ?? string.Empty,
            BatchName = e.Class?.Batch?.Name ?? string.Empty,
            InstituteName = e.Class?.Institute?.Name ?? string.Empty,
            Status = e.Status,
            StatusDisplay = e.Status.ToString(),
            RequestedAt = e.RequestedAt,
            ApprovedAt = e.ApprovedAt,
            //RejectionReason = e.RejectionReason
        };
    }
}