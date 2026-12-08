using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTO
{
    public class ReviewEnrollmentDto
    {
        [Required]
        public bool IsApproved { get; set; } // true = Accept (Approve), false = Reject

        [MaxLength(300)]
        public string? RejectionReason { get; set; }
    }
}
