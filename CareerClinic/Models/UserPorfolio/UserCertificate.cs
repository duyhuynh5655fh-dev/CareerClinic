using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareerClinic.Models;

[Table("user_certificates")]
public class UserCertificate
{
    [Key]
    public int Id { get; set; }

    public int UserPortfolioId { get; set; }

    [ForeignKey(nameof(UserPortfolioId))]
    public UserPortfolio UserPortfolio { get; set; } = null!;

    public string? Title { get; set; }
    public string? Issuer  { get; set; }
    public DateTime IssueDate  { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}