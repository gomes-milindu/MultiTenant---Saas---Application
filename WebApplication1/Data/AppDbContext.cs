using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using WebApplication1.Models.Academic;
using WebApplication1.Models.Auth;
using WebApplication1.Models.Subscriptions;
using WebApplication1.Models.Subscrition;
using WebApplication1.Models.System;
using WebApplication1.Security;

namespace WebApplication1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<UserCredential> UserCredentials { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        public DbSet<ForgotPassword> ForgotPassword { get; set; }

        public DbSet<Institute> Institutes { get; set; }

        public DbSet<Batch> Batches => Set<Batch>();

        public DbSet<Subject> Subjects { get; set; }

        public DbSet<Class> Classes  { get; set; }

        public DbSet<ClassFeePlan> ClassFeePlans => Set<ClassFeePlan>();

        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        public DbSet<Package> Packages => Set<Package>();

        public DbSet<TeacherPackage> TeacherPackages => Set<TeacherPackage>();

        public DbSet<PackageReminderSetting> PackageReminderSettings => Set<PackageReminderSetting>();
        public DbSet<PackageReminderTargetTeacher> PackageReminderTargetTeachers => Set<PackageReminderTargetTeacher>();
        public DbSet<TeacherProfile> TeacherProfiles => Set<TeacherProfile>();

        public DbSet<AdminTeacherBroadcastLog> AdminTeacherBroadcastLogs => Set<AdminTeacherBroadcastLog>();
        public DbSet<ClassInvoice> ClassInvoices => Set<ClassInvoice>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            modelBuilder.Entity<User>()
                .HasOne(u => u.Credential)
                .WithOne(c => c.User)
                .HasForeignKey<UserCredential>(c => c.UserId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Profile)
                .WithOne(p => p.User)
                .HasForeignKey<UserProfile>(p => p.UserId);

            var piiConverter = new ValueConverter<string?, string?>(
                v => PiiEncryptionHelper.Encrypt(v),
                v => PiiEncryptionHelper.Decrypt(v)
            );

            modelBuilder.Entity<UserProfile>(entity =>
            {
                entity.Property(p => p.Email).HasConversion(piiConverter);
                entity.Property(p => p.PhoneNumber).HasConversion(piiConverter);
                entity.Property(p => p.NationalId).HasConversion(piiConverter);
                entity.Property(p => p.Address).HasConversion(piiConverter);

                // Search සඳහා Indexes
                entity.HasIndex(p => p.EmailHash);
                entity.HasIndex(p => p.PhoneNumberHash);
                entity.HasIndex(p => p.NationalIdHash);
            });

            // Automatically convert all table names to lowercase (users, usercredentials, userprofiles, etc.)
            //foreach (var entity in modelBuilder.Model.GetEntityTypes())
            //{
            //    var tableName = entity.GetTableName();
            //    if (tableName != null)
            //    {
            //        entity.SetTableName(tableName.ToLowerInvariant());
            //    }
            //}

            modelBuilder.Entity<Institute>(entity =>
            {
                entity.ToTable("Institutes");
                entity.HasKey(i => i.Id);

                entity.Property(i => i.Name).IsRequired().HasMaxLength(150);
                entity.Property(i => i.Description).HasMaxLength(500);

                // Relationship to Users (Owner)
                entity.HasOne(i => i.OwnerUser)
                      .WithMany()
                      .HasForeignKey(i => i.OwnerUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relationship to Users (Creator)
                entity.HasOne(i => i.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(i => i.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            modelBuilder.Entity<Batch>(entity =>
            {
                entity.ToTable("Batches");
                entity.HasKey(b => b.Id);

                // Foreign Key to Institute
                entity.HasOne(b => b.Institute)
                      .WithMany()
                      .HasForeignKey(b => b.InstituteId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Foreign Key to Teacher (Owner)
                entity.HasOne(b => b.OwnerTeacher)
                      .WithMany()
                      .HasForeignKey(b => b.OwnerTeacherId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Foreign Key to Creator (Audit)
                entity.HasOne(b => b.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(b => b.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // 🟢 1. Foreign Key එක වෙනුවෙන් InstituteId එකට වෙනම Index එකක් (MySQL Error එක නැතිවීමට මෙය අනිවාර්යයි)
                entity.HasIndex(b => b.InstituteId);

                // 🟢 2. අලුත් Composite Unique Index එක (Institute + Teacher + Name)
                entity.HasIndex(b => new { b.InstituteId, b.OwnerTeacherId, b.Name }).IsUnique();
            });

            modelBuilder.Entity<Subject>(entity =>
            {
                entity.ToTable("Subjects");
                entity.HasKey(s => s.Id);

                entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Description).HasMaxLength(300);

                // Owner (Teacher) Relationship
                entity.HasOne(s => s.OwnerUser)
                      .WithMany()
                      .HasForeignKey(s => s.OwnerUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Creator (Admin or Teacher) Relationship
                entity.HasOne(s => s.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(s => s.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // එකම Teacher ට එකම නමින් Subject දෙකක් සෑදීම වැළැක්වීමට
                entity.HasIndex(s => new { s.OwnerUserId, s.Name }).IsUnique();
            });


            modelBuilder.Entity<Class>(entity =>
            {
                entity.ToTable("Classes");
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Title).IsRequired().HasMaxLength(150);
                entity.Property(c => c.Schedule).HasMaxLength(150);

                // Relationship to Institute
                entity.HasOne(c => c.Institute)
                      .WithMany()
                      .HasForeignKey(c => c.InstituteId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Relationship to Batch
                entity.HasOne(c => c.Batch)
                      .WithMany()
                      .HasForeignKey(c => c.BatchId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relationship to Subject
                entity.HasOne(c => c.Subject)
                      .WithMany()
                      .HasForeignKey(c => c.SubjectId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relationship to Teacher (User)
                entity.HasOne(c => c.Teacher)
                      .WithMany()
                      .HasForeignKey(c => c.TeacherUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relationship to Creator (User)
                entity.HasOne(c => c.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(c => c.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // එකම Institute එකක් තුළ එකම Batch එකට එකම විෂය සඳහා එකම මාතෘකාවෙන් Classes duplicate වීම වැළැක්වීමට
                entity.HasIndex(c => new { c.InstituteId, c.BatchId, c.SubjectId, c.Title }).IsUnique();
            });

            modelBuilder.Entity<ClassFeePlan>(entity =>
            {
                entity.ToTable("Class_Fee_Plans");
                entity.HasKey(fp => fp.Id);

                // මුදල් අගය සඳහා Precision එක නියම කිරීම
                entity.Property(fp => fp.MonthlyFee)
                      .IsRequired()
                      .HasColumnType("decimal(18,2)");

                // Relationship to Class (පන්තියක් මැකුවහොත් ඊට අදාළ Fee Plans ද මැකී යයි)
                entity.HasOne(fp => fp.Class)
                      .WithMany(c => c.FeePlans)
                      .HasForeignKey(fp => fp.ClassId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Relationship to Creator User
                entity.HasOne(fp => fp.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(fp => fp.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // ClassId මත Index එකක් (Query speed වැඩි කිරීමට)
                entity.HasIndex(fp => new { fp.ClassId, fp.IsActive });
            });

            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.ToTable("Enrollments");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Status)
                      .IsRequired();

                entity.Property(e => e.RequestedAt)
                      .IsRequired();

                entity.Property(e => e.AgreedMonthlyFee)
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.Notes)
                      .HasMaxLength(500);

                entity.HasOne(e => e.Student)
                      .WithMany()
                      .HasForeignKey(e => e.StudentUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Class)
                      .WithMany()
                      .HasForeignKey(e => e.ClassId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Batch)
                      .WithMany()
                      .HasForeignKey(e => e.BatchId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Approver)
                      .WithMany()
                      .HasForeignKey(e => e.ApprovedBy)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new
                {
                    e.StudentUserId,
                    e.ClassId
                });

                entity.HasIndex(e => new
                {
                    e.ClassId,
                    e.Status
                });
            });


            modelBuilder.Entity<Package>(entity =>
            {
                entity.ToTable("Packages"); 
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Price).HasColumnType("decimal(18,2)");

                entity.HasIndex(p => p.Code).IsUnique();
            });

            modelBuilder.Entity<TeacherPackage>(entity =>
            {
                entity.ToTable("TeacherPackages");
                entity.HasKey(tp => tp.Id);

                entity.Property(tp => tp.PricePaid).HasColumnType("decimal(18,2)");

                // Relationships
                entity.HasOne(tp => tp.User)
                      .WithMany()
                      .HasForeignKey(tp => tp.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(tp => tp.Package)
                      .WithMany()
                      .HasForeignKey(tp => tp.PackageId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TeacherProfile>(entity =>
            {
                entity.ToTable("TeacherProfiles");
                entity.HasKey(tp => tp.UserId);

                entity.Property(tp => tp.ProfilePictureUrl).HasMaxLength(500);
                entity.Property(tp => tp.QrCodeImageUrl).IsRequired().HasMaxLength(500);
                entity.Property(tp => tp.QrTargetLink).IsRequired().HasMaxLength(300);
                entity.Property(tp => tp.Subject).IsRequired().HasMaxLength(100);
                entity.Property(tp => tp.TeachingLevel).IsRequired();
                entity.Property(tp => tp.Qualifications).HasMaxLength(200);
                entity.Property(tp => tp.Bio).HasMaxLength(1000);

                // Users table එක සමඟ 1-to-1 සම්බන්ධතාවය
                entity.HasOne(tp => tp.User)
                      .WithOne()
                      .HasForeignKey<TeacherProfile>(tp => tp.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ClassInvoice>(entity =>
            {
                entity.ToTable("ClassInvoices");
                entity.HasKey(i => i.Id);

                entity.HasIndex(i => i.InvoiceNumber).IsUnique();
                entity.HasIndex(i => new { i.ClassId, i.StudentUserId, i.BillingYear, i.BillingMonth }).IsUnique();

                entity.HasOne(i => i.Institute).WithMany().HasForeignKey(i => i.InstituteId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(i => i.Class).WithMany().HasForeignKey(i => i.ClassId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(i => i.Student).WithMany().HasForeignKey(i => i.StudentUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(i => i.FeePlan).WithMany().HasForeignKey(i => i.ClassFeePlanId).OnDelete(DeleteBehavior.Restrict);
            });
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<UserProfile>())
            {
                if (entry.State is EntityState.Added or EntityState.Modified)
                {
                    entry.Entity.EmailHash = PiiEncryptionHelper.ComputeBlindIndex(entry.Entity.Email);
                    entry.Entity.PhoneNumberHash = PiiEncryptionHelper.ComputeBlindIndex(entry.Entity.PhoneNumber);
                    entry.Entity.NationalIdHash = PiiEncryptionHelper.ComputeBlindIndex(entry.Entity.NationalId);
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
