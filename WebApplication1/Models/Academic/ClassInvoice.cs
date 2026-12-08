using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication1.Models.Auth;
using WebApplication1.Models.Enums;

namespace WebApplication1.Models.Academic;

[Table("ClassInvoices")]
public class ClassInvoice
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Required]
    public Guid InstituteId { get; set; }

    [Required]
    public Guid ClassId { get; set; }

    [Required]
    public Guid StudentUserId { get; set; }

    [Required]
    public Guid ClassFeePlanId { get; set; }

    [Required]
    public int BillingYear { get; set; } 

    [Required]
    [Range(1, 12)]
    public int BillingMonth { get; set; } 

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;

    public DateTime DueDate { get; set; }
    public DateTime? PaidAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(InstituteId))]
    public Institute Institute { get; set; } = null!;

    [ForeignKey(nameof(ClassId))]
    public Class Class { get; set; } = null!;

    [ForeignKey(nameof(StudentUserId))]
    public User Student { get; set; } = null!;

    [ForeignKey(nameof(ClassFeePlanId))]
    public ClassFeePlan FeePlan { get; set; } = null!;
}