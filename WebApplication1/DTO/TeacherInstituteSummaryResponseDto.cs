namespace WebApplication1.DTO
{
    public class TeacherInstituteSummaryResponseDto
    {
        public Guid TeacherId { get; set; }
        public int TotalInstitutesCount { get; set; }
        public IEnumerable<InstituteResponseDto> Institutes { get; set; } = new List<InstituteResponseDto>();
    }
}
