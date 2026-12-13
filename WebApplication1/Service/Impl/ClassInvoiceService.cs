using System.Linq;
using WebApplication1.DTO;
using WebApplication1.DTOs.Academic.ClassInvoice;
using WebApplication1.Extensions;
using WebApplication1.Models.Academic;
using WebApplication1.Models.Enums;
using WebApplication1.Repository.Interface;
using WebApplication1.Service.Interface;

namespace WebApplication1.Service.Impl
{
    public class ClassInvoiceService : IClassInvoiceService
    {
        private readonly IClassInvoiceRepository classInvoiceRepository;
        private readonly IEnrollmentRepository enrollmentRepository;
        private readonly IClassRepository classRepository;
        private readonly IClassFeePlanRepository classFeePlanRepository;
        

        public ClassInvoiceService(IClassInvoiceRepository classInvoiceRepository, IEnrollmentRepository enrollmentRepository, IClassRepository classRepository, IClassFeePlanRepository classFeePlanRepository)
        {
            this.classInvoiceRepository = classInvoiceRepository;
            this.enrollmentRepository = enrollmentRepository;
            this.classRepository = classRepository;
            this.classFeePlanRepository = classFeePlanRepository;
            
        }

        private async Task SyncInvoicesForEnrollmentAsync(Enrollment enrollment)
        {
            var classEntity = await classRepository.GetByIdAsync(enrollment.ClassId);
            if (classEntity == null) return;

            var activeFeePlan = await classFeePlanRepository.GetActivePlanByClassIdAsync(enrollment.ClassId);
            if (activeFeePlan == null) return;

            var startDate = enrollment.ApprovedAt ?? enrollment.RequestedAt;
            var current = new DateTime(startDate.Year, startDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var now = DateTime.UtcNow;
            var end = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            while (current <= end)
            {
                var existing = await classInvoiceRepository.GetByStudentClassAndMonthAsync(
                    enrollment.ClassId, enrollment.StudentUserId, current.Year, current.Month);

                if (existing == null)
                {
                    var invoiceNumber = $"INV-{current.Year}{current.Month:D2}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
                    var dueDate = new DateTime(current.Year, current.Month, DateTime.DaysInMonth(current.Year, current.Month), 23, 59, 59, DateTimeKind.Utc);

                    var newInvoice = new ClassInvoice
                    {
                        Id = Guid.NewGuid(),
                        InvoiceNumber = invoiceNumber,
                        InstituteId = classEntity.InstituteId,
                        ClassId = enrollment.ClassId,
                        StudentUserId = enrollment.StudentUserId,
                        ClassFeePlanId = activeFeePlan.Id,
                        BillingYear = current.Year,
                        BillingMonth = current.Month,
                        Amount = activeFeePlan.MonthlyFee,
                        Status = InvoiceStatus.Pending,
                        DueDate = dueDate,
                        CreatedAt = DateTime.UtcNow
                    };

                    await classInvoiceRepository.CreateAsync(newInvoice);
                }

                current = current.AddMonths(1);
            }
        }

        public async Task<StudentFeeSummaryDto> GetStudentFeeSummaryAsync(Guid studentUserId, InvoiceStatus? status = null)
        {
            
            var enrollments = await enrollmentRepository.GetByStudentIdAsync(studentUserId);
            foreach (var enrollment in enrollments.Where(e => e.Status == EnrollmentStatus.Approved))
            {
                await SyncInvoicesForEnrollmentAsync(enrollment);
            }

            
            var allInvoices = (await classInvoiceRepository.GetByStudentIdAsync(studentUserId, null)).ToList();
            var pendingInvoices = allInvoices.Where(i => i.Status == InvoiceStatus.Pending || i.Status == InvoiceStatus.Overdue).ToList();
            var paidInvoices = allInvoices.Where(i => i.Status == InvoiceStatus.Paid).ToList();

            var filtered = status.HasValue   ? allInvoices.Where(i => i.Status == status.Value) : allInvoices;

            return new StudentFeeSummaryDto
            {
                StudentUserId = studentUserId,
                TotalPendingAmount = pendingInvoices.Sum(i => i.Amount),
                TotalPaidAmount = paidInvoices.Sum(i => i.Amount),
                PendingInvoicesCount = pendingInvoices.Count,
                PaidInvoicesCount = paidInvoices.Count,
                Invoices = filtered.Select(i => ClassInvoiceMappingExtensions.MapToDto(i)).ToList()
            };
        }


        public async Task<TeacherFeeSummaryDto> GetTeacherFeeSummaryAsync(Guid teacherUserId, Guid? classId = null, int? year = null, int? month = null, InvoiceStatus? status = null)
        {
            var approvedEnrollments = await enrollmentRepository.GetApprovedEnrollmentsByTeacherIdAsync(teacherUserId, classId);
            foreach (var enrollment in approvedEnrollments)
            {
                await SyncInvoicesForEnrollmentAsync(enrollment);
            }

            var (totalPending, totalPaid, pendingCount, paidCount) = await classInvoiceRepository.GetTeacherSummaryTotalsAsync(teacherUserId, classId, year, month);

            var filteredInvoices = await classInvoiceRepository.GetByTeacherIdAsync(teacherUserId, classId, year, month, status);

            return new TeacherFeeSummaryDto
            {
                TeacherUserId = teacherUserId,
                TotalPendingAmount = totalPending,
                TotalPaidAmount = totalPaid,
                PendingInvoicesCount = pendingCount,
                PaidInvoicesCount = paidCount,
                Invoices = filteredInvoices.Select(i => ClassInvoiceMappingExtensions.MapToDto(i)).ToList()
            };
        }

    }
}
