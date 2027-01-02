namespace CareerClinic.Services.JobApplication.Matching;

using CareerClinic.Models;
using CareerClinic.Models.DTOs;
using CareerClinic.Services.JobApplication.Extraction;

public class ContextMatchingService : IContextMatchingService
{
    private readonly ProfileService _profileService;
    private readonly PortfolioService _portfolioService;
    private readonly JobExtractionService _jobExtractionService;

    public UserProfile? UserProfile { get; set; }
    public ICollection<UserPortfolio> UserPortfolios { get; set; } = new List<UserPortfolio>();

    public bool isLoading { get; set; } = false;

    public ContextMatchingService(
        ProfileService profileService,
        PortfolioService portfolioService,
        JobExtractionService jobExtractionService)
    {
        _profileService = profileService;
        _portfolioService = portfolioService;
        _jobExtractionService = jobExtractionService;
    }
    
    
    public async Task<(UserProfile? Profile, ICollection<UserPortfolio> Portfolios)> LoadInitialDataAsync(
        string userId, 
        CancellationToken ct = default)
    {
        try
        {
            isLoading = true;
            UserProfile? UserProfile = await _profileService.GetProfileAsync(userId);
            ICollection<UserPortfolio> UserPortfolios = await _portfolioService.GetPortfoliosAsync(userId);
            return (UserProfile, UserPortfolios);
        }
        catch (Exception ex)
        {
            // Handle exceptions as needed
            throw new ApplicationException("Error loading initial data", ex);
        }
        finally
        {
            isLoading = false;
        }
    }

    // Called on POST /jobanalyse to build the CVGenerationContext
    public async Task<CVGenerationContext> BuildContextAsync(
        UserProfile UserProfile,
        ICollection<UserPortfolio> ChosenUserPortfolios,
        JobPostingDto JobPosting,
        CancellationToken ct = default)
    {
        return new CVGenerationContext
        {
            UserProfile = UserProfile,
            UserPortfolios = ChosenUserPortfolios,
            JobPosting = JobPosting
        };
    }
}