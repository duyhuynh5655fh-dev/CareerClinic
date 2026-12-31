using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareerClinic.Models;

[Table("user_experiences")]
public class UserExperience
{
    [Key]
    public int Id { get; set; }

    public int UserPortfolioId { get; set; }

    [ForeignKey(nameof(UserPortfolioId))]
    public UserPortfolio UserPortfolio { get; set; } = null!;

    public string? Position { get; set; }
    public string? Company { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Description { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}