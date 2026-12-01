using WebApplication1.Models.Enums;

namespace WebApplication1.DTOs.Academic.Enrollment;

public class EnrollmentRequestItemDto
{
    public Guid EnrollmentId { get; set; }
    public Guid StudentUserId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentUsername { get; set; } = string.Empty;
    public string? StudentEmail { get; set; }
    public string? StudentPhoneNumber { get; set; }
    public Guid ClassId { get; set; }
    public string ClassTitle { get; set; } = string.Empty;
    public Guid TeacherUserId { get; set; }
    public string TeacherUsername { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string BatchName { get; set; } = string.Empty;
    public string InstituteName { get; set; } = string.Empty;
    public EnrollmentStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }
}