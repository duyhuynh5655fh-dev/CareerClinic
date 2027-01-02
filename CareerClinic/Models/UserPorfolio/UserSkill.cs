using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareerClinic.Models;

[Table("user_skills")]
public class UserSkill
{
    [Key]
    public int Id { get; set; }

    public int UserPortfolioId { get; set; }

    [ForeignKey(nameof(UserPortfolioId))]
    public UserPortfolio UserPortfolio { get; set; } = null!;

    public string? Name { get; set; }
    public string? Kategorie  { get; set; }
    public string? Level  { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}