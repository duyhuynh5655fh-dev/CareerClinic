using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareerClinic.Models;

[Table("user_education")]
public class UserEducation
{
    [Key]
    public int Id { get; set; }
    public int UserPortfolioId { get; set; }

    [ForeignKey(nameof(UserPortfolioId))]
    public UserPortfolio UserPortfolio { get; set; } = null!;

    public string? Degree { get; set; }
    public string? Institution  { get; set; }
    public string? FieldOfStudy  { get; set; }
    public string? Grade  { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}