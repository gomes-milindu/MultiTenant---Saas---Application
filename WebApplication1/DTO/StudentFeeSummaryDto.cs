using WebApplication1.DTOs.Academic.ClassInvoice;

namespace WebApplication1.DTO
{
    public class StudentFeeSummaryDto
    {
        public Guid StudentUserId { get; set; }
        public decimal TotalPendingAmount { get; set; } // කොච්චරක් ගෙවන්න තියෙනවද
        public decimal TotalPaidAmount { get; set; }    // මුළු ගෙවා ඇති ගණන
        public int PendingInvoicesCount { get; set; }
        public int PaidInvoicesCount { get; set; }
        public IEnumerable<ClassInvoiceResponseDto> Invoices { get; set; } = new List<ClassInvoiceResponseDto>();
    }
}
