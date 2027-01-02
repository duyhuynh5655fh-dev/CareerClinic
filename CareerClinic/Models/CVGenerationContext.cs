using CareerClinic.Models.DTOs;
namespace CareerClinic.Models;
public class CVGenerationContext
{
    public UserProfile? UserProfile { get; set; }
    public ICollection<UserPortfolio> UserPortfolios { get; set; } = new List<UserPortfolio>();
    public JobPostingDto? JobPosting { get; set; }
}