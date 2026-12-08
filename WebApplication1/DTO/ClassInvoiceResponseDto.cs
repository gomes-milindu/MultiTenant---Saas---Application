using WebApplication1.Models.Enums;

namespace WebApplication1.DTOs.Academic.ClassInvoice;

public class ClassInvoiceResponseDto
{
    public Guid InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;

    public Guid ClassId { get; set; }
    public string ClassTitle { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string BatchName { get; set; } = string.Empty;
    public string InstituteName { get; set; } = string.Empty;

    public Guid StudentUserId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentUsername { get; set; } = string.Empty;

    public int BillingYear { get; set; }
    public int BillingMonth { get; set; }
    public string BillingPeriodDisplay { get; set; } = string.Empty; // උදා: "2026-12"

    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty; // "Pending" or "Paid"
    public bool IsPaid { get; set; }

    public DateTime DueDate { get; set; }
    public DateTime? PaidAt { get; set; } // කවදද ගෙවලා තියෙන්නේ
    public DateTime CreatedAt { get; set; }
}