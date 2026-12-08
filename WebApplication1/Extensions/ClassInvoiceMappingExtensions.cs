using WebApplication1.DTOs.Academic.ClassInvoice;
using WebApplication1.Models.Enums;

namespace WebApplication1.Extensions;

public class ClassInvoiceMappingExtensions
{
    public static ClassInvoiceResponseDto MapToDto(Models.Academic.ClassInvoice i)
    {
        var fullName = i.Student?.Profile != null
            ? $"{i.Student.Profile.FirstName} {i.Student.Profile.LastName}".Trim()
            : string.Empty;

        return new ClassInvoiceResponseDto
        {
            InvoiceId = i.Id,
            InvoiceNumber = i.InvoiceNumber,
            ClassId = i.ClassId,
            ClassTitle = i.Class?.Title ?? string.Empty,
            SubjectName = i.Class?.Subject?.Name ?? string.Empty,
            BatchName = i.Class?.Batch?.Name ?? string.Empty,
            InstituteName = i.Class?.Institute?.Name ?? string.Empty,
            StudentUserId = i.StudentUserId,
            StudentName = !string.IsNullOrWhiteSpace(fullName) ? fullName : (i.Student?.Username ?? string.Empty),
            StudentUsername = i.Student?.Username ?? string.Empty,
            BillingYear = i.BillingYear,
            BillingMonth = i.BillingMonth,
            BillingPeriodDisplay = $"{i.BillingYear}-{i.BillingMonth:D2}",
            Amount = i.Amount,
            Status = i.Status,
            StatusDisplay = i.Status.ToString(),
            IsPaid = i.Status == InvoiceStatus.Paid,
            DueDate = i.DueDate,
            PaidAt = i.PaidAt,
            CreatedAt = i.CreatedAt
        };
    }
}