using System.ComponentModel.DataAnnotations;
using WebApplication1.Models.Enums;

namespace WebApplication1.DTO
{
    public class UpdateInstituteDto
    {
        [Required(ErrorMessage = "Institute name is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Institute name must be between 2 and 150 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        // SuperAdmin හට පමණක් වෙනස් කළ හැකි fields (Teacher එව්වත් Service එකෙන් ignore කරයි)
        public InstituteStatus? Status { get; set; }
        public string? TeacherUsername { get; set; }
    }
}
