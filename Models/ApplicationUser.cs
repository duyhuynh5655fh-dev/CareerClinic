using Microsoft.AspNetCore.Identity;

namespace CareerClinic.Models;

public class ApplicationUser : IdentityUser
{
    public UserProfile? Profile { get; set; }
    public ICollection<UserPortfolio>? UserPortfolios { get; set; } = new List<UserPortfolio>();
}