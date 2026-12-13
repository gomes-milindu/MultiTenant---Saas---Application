using WebApplication1.Models.Academic;
using WebApplication1.Models.Enums;

namespace WebApplication1.Repository.Interface
{
    public interface IClassInvoiceRepository
    {
        Task<IEnumerable<Models.Academic.ClassInvoice>> GetByStudentIdAsync(Guid studentUserId, InvoiceStatus? status = null);

        Task<ClassInvoice?> GetByStudentClassAndMonthAsync(Guid classId, Guid studentUserId, int year, int month);

        Task<ClassInvoice> CreateAsync(ClassInvoice invoice);

        Task<(decimal TotalPending, decimal TotalPaid, int PendingCount, int PaidCount)> GetTeacherSummaryTotalsAsync(Guid teacherUserId, Guid? classId = null, int? year = null, int? month = null);

        Task<IEnumerable<ClassInvoice>> GetByTeacherIdAsync(Guid teacherUserId, Guid? classId = null, int? year = null, int? month = null, InvoiceStatus? status = null);
    }
}
