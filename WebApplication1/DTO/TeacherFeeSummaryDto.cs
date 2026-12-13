using WebApplication1.DTOs.Academic.ClassInvoice;

namespace WebApplication1.DTO
{
    public class TeacherFeeSummaryDto
    {
        public Guid TeacherUserId { get; set; }
        public decimal TotalPendingAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public int PendingInvoicesCount { get; set; }
        public int PaidInvoicesCount { get; set; }
        public IEnumerable<ClassInvoiceResponseDto> Invoices { get; set; } = new List<ClassInvoiceResponseDto>();
    }
}
