namespace CareerClinic.Services.JobApplication.Matching;

using CareerClinic.Models;
using CareerClinic.Models.DTOs;

/*
 * This interface defines a service for matching user profiles and portfolios with job postings.
 * Implementations of this interface should handle the logic for loading initial data and building context for CV generation.
 */
public interface IContextMatchingService
{
    Task<(UserProfile? Profile, ICollection<UserPortfolio> Portfolios)> LoadInitialDataAsync(
        string userId, 
        CancellationToken ct = default);

    Task<CVGenerationContext> BuildContextAsync(
        UserProfile UserProfile,
        ICollection<UserPortfolio> ChosenUserPortfolios,
        JobPostingDto JobPosting,
        CancellationToken ct = default);
}