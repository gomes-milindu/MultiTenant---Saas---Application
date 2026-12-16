using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTO
{
    public class UpdatePackageDto
    {
        [MaxLength(50)]
        public string? Code { get; set; }

        [MaxLength(100)]
        public string? Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public decimal? Price { get; set; }

        [MaxLength(10)]
        public string? Currency { get; set; }

        [Range(1, 3650, ErrorMessage = "Duration must be at least 1 day.")]
        public int? DurationDays { get; set; }

        public bool? IsFree { get; set; }

        public int? MaxStudents { get; set; }
        public int? MaxClasses { get; set; }
        public int? MaxBatches { get; set; }
        public int? MaxRecordedLessons { get; set; }

        public bool? IsActive { get; set; }
        public int? SortOrder { get; set; }
    }
}
