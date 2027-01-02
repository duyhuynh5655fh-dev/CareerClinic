using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareerClinic.Models;

[Table("user_projects")]
public class UserProject
{
    [Key]
    public int Id { get; set; }

    public int UserPortfolioId { get; set; }

    [ForeignKey(nameof(UserPortfolioId))]
    public UserPortfolio UserPortfolio { get; set; } = null!;

    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? TechnologiesUsed { get; set; }
    public string? ProjectLink { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}