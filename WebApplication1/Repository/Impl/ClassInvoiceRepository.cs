using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models.Academic;
using WebApplication1.Models.Enums;
using WebApplication1.Repository.Interface;

namespace WebApplication1.Repository.Impl
{
    public class ClassInvoiceRepository : IClassInvoiceRepository
    {
        private readonly AppDbContext _context;

        public ClassInvoiceRepository(AppDbContext context)
        {
            _context = context;
        }

        private IQueryable<ClassInvoice> BaseQuery()
        {
            return _context.ClassInvoices
                .Include(i => i.Class)
                    .ThenInclude(c => c.Subject)
                .Include(i => i.Class)
                    .ThenInclude(c => c.Batch)
                .Include(i => i.Class)
                    .ThenInclude(c => c.Institute)
                .Include(i => i.Student)
                    .ThenInclude(u => u.Profile);
        }

        public async Task<IEnumerable<ClassInvoice>> GetByStudentIdAsync(Guid studentUserId, InvoiceStatus? status = null)
        {
            var query = BaseQuery().Where(i => i.StudentUserId == studentUserId);

            if (status.HasValue)
                query = query.Where(i => i.Status == status.Value);

            return await query
                .OrderByDescending(i => i.BillingYear)
                .ThenByDescending(i => i.BillingMonth)
                .ThenByDescending(i => i.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ClassInvoice?> GetByStudentClassAndMonthAsync(Guid classId, Guid studentUserId, int year, int month)
        {
            return await _context.ClassInvoices
                .Include(i => i.Class)
                    .ThenInclude(c => c.Subject)
                .Include(i => i.Class)
                    .ThenInclude(c => c.Batch)
                .Include(i => i.Class)
                    .ThenInclude(c => c.Institute)
                .Include(i => i.Student)
                    .ThenInclude(u => u.Profile)
                .FirstOrDefaultAsync(i =>
                    i.ClassId == classId &&
                    i.StudentUserId == studentUserId &&
                    i.BillingYear == year &&
                    i.BillingMonth == month);
        }

        public async Task<ClassInvoice> CreateAsync(ClassInvoice invoice)
        {
            await _context.ClassInvoices.AddAsync(invoice);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task<(decimal TotalPending, decimal TotalPaid, int PendingCount, int PaidCount)> GetTeacherSummaryTotalsAsync(Guid teacherUserId, Guid? classId = null, int? year = null, int? month = null)
        {
            var query = _context.ClassInvoices
                .Where(i => i.Class.TeacherUserId == teacherUserId);

            if (classId.HasValue && classId.Value != Guid.Empty)
                query = query.Where(i => i.ClassId == classId.Value);

            if (year.HasValue)
                query = query.Where(i => i.BillingYear == year.Value);

            if (month.HasValue)
                query = query.Where(i => i.BillingMonth == month.Value);

            var grouped = await query
                .GroupBy(i => i.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count(),
                    Total = g.Sum(x => x.Amount)
                })
                .ToListAsync();

            var totalPending = grouped
                .Where(x => x.Status == InvoiceStatus.Pending || x.Status == InvoiceStatus.Overdue)
                .Sum(x => x.Total);

            var pendingCount = grouped
                .Where(x => x.Status == InvoiceStatus.Pending || x.Status == InvoiceStatus.Overdue)
                .Sum(x => x.Count);

            var totalPaid = grouped
                .Where(x => x.Status == InvoiceStatus.Paid)
                .Sum(x => x.Total);

            var paidCount = grouped
                .Where(x => x.Status == InvoiceStatus.Paid)
                .Sum(x => x.Count);

            return (totalPending, totalPaid, pendingCount, paidCount);
        }

        public async Task<IEnumerable<ClassInvoice>> GetByTeacherIdAsync(Guid teacherUserId, Guid? classId = null, int? year = null, int? month = null, InvoiceStatus? status = null)
        {
            var query = _context.ClassInvoices
                .Include(i => i.Class).ThenInclude(c => c.Subject)
                .Include(i => i.Class).ThenInclude(c => c.Batch)
                .Include(i => i.Class).ThenInclude(c => c.Institute)
                .Include(i => i.Student).ThenInclude(u => u.Profile)
                .Where(i => i.Class.TeacherUserId == teacherUserId);

            if (classId.HasValue && classId.Value != Guid.Empty)
                query = query.Where(i => i.ClassId == classId.Value);

            if (year.HasValue)
                query = query.Where(i => i.BillingYear == year.Value);

            if (month.HasValue)
                query = query.Where(i => i.BillingMonth == month.Value);

            if (status.HasValue)
                query = query.Where(i => i.Status == status.Value);

            return await query
                .OrderByDescending(i => i.BillingYear)
                .ThenByDescending(i => i.BillingMonth)
                .ThenByDescending(i => i.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
