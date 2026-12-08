using WebApplication1.DTO;
using WebApplication1.DTOs.Academic.ClassInvoice;
using WebApplication1.Models.Enums;

namespace WebApplication1.Service.Interface
{
    public interface IClassInvoiceService
    {
        Task<StudentFeeSummaryDto> GetStudentFeeSummaryAsync(Guid targetStudentId, InvoiceStatus? status);
       // Task<IEnumerable<ClassInvoiceResponseDto>> GetStudentInvoicesAsync(Guid studentUserId, InvoiceStatus? status = null);
    }
}
