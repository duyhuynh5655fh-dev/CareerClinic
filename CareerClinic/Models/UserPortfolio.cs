using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareerClinic.Models;

[Table("user_portfolios")]
public class UserPortfolio
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public string? Title { get; set; }
    public string? TargetRole { get; set; }

    public ICollection<UserEducation> Educations { get; set; } = new List<UserEducation>();
    public ICollection<UserExperience> Experiences { get; set; } = new List<UserExperience>();
    public ICollection<UserProject> Projects { get; set; } = new List<UserProject>();

    public ICollection<UserSkill> Skills { get; set; } = new List<UserSkill>();
    public ICollection<UserCertificate> Certificates { get; set; } = new List<UserCertificate>();

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}