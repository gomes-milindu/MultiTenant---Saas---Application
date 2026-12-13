using WebApplication1.DTO;
using WebApplication1.DTOs.Academic.ClassInvoice;
using WebApplication1.Models.Enums;

namespace WebApplication1.Service.Interface
{
    public interface IClassInvoiceService
    {
        Task<StudentFeeSummaryDto> GetStudentFeeSummaryAsync(Guid targetStudentId, InvoiceStatus? status);
        // IClassInvoiceService.cs වෙත:
        Task<TeacherFeeSummaryDto> GetTeacherFeeSummaryAsync(Guid teacherUserId, Guid? classId = null, int? year = null, int? month = null, InvoiceStatus? status = null);
        // Task<IEnumerable<ClassInvoiceResponseDto>> GetStudentInvoicesAsync(Guid studentUserId, InvoiceStatus? status = null);
    }
}
