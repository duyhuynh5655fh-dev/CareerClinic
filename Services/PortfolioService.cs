using CareerClinic.Models;
using CareerClinic.Data;
using Microsoft.EntityFrameworkCore;
using CareerClinic.Models.DTOs;

namespace CareerClinic.Services;

public  class PortfolioService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    public PortfolioService(
    IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // GET: Fetch all portfolios by UserId (Only return Id, Title, TargetRole, and UpdatedAtUtc)
    public async Task<ICollection<UserPortfolio>?> GetPortfoliosAsync(string userId)
    {
        await using var context =
        await _contextFactory.CreateDbContextAsync();

        return await context.UserPortfolios
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => new UserPortfolio
            {
                Id = p.Id,
                Title = p.Title,
                TargetRole = p.TargetRole,
                UpdatedAtUtc = p.UpdatedAtUtc
            })
            .ToListAsync();
    }

    // GET: Fetch a single portfolio by Id
    public async Task<UserPortfolio?> GetPortfolioByIdAsync(int portfolioId, string userId)
    {
        await using var context =
        await _contextFactory.CreateDbContextAsync();

        return await context.UserPortfolios
        .Include(p => p.Educations)
        .Include(p => p.Experiences)
        .Include(p => p.Projects)
        .Include(p => p.Skills)
        .Include(p => p.Certificates)
        .AsSplitQuery() // Prevents massive SQL JOINs when loading 5 collections
        .FirstOrDefaultAsync(p => p.Id == portfolioId && p.UserId == userId);
    }

    // ADD: Create a new portfolio
    public async Task<UserPortfolio> AddNewPortfolioAsync(string userId, PortfolioData newPortfolio)
    {
        UserPortfolio portfolio = new UserPortfolio
        {
            UserId = userId,
            Title = newPortfolio.Title,
            TargetRole = newPortfolio.TargetRole,
            Educations = newPortfolio.Educations,
            Experiences = newPortfolio.Experiences,
            Projects = newPortfolio.Projects,
            Skills = newPortfolio.Skills,
            Certificates = newPortfolio.Certificates,
            UpdatedAtUtc = newPortfolio.UpdatedAtUtc
        };

        await using var context =
        await _contextFactory.CreateDbContextAsync();

        context.UserPortfolios.Add(portfolio);
        await context.SaveChangesAsync();
        return portfolio;
    }

    // UPDATE: Change existing portfolio
    public async Task<bool> UpdatePortfolioAsync(int portfolioId, UserPortfolio updatedPortfolio)
    {
        await using var context =
        await _contextFactory.CreateDbContextAsync();

        var existing = await context.UserPortfolios.FindAsync(portfolioId);
        if (existing is null)
        {
            return false;
        }

        // Copies matching property values from updatedProfile onto existing
        context.Entry(existing).CurrentValues.SetValues(updatedPortfolio);
        await context.SaveChangesAsync();
        return true;
    }

    // DELETE: Remove a portfolio by Id
    public async Task<bool> DeletePortfolioAsync(int portfolioId, string userId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        
        var existing = await context.UserPortfolios.FirstOrDefaultAsync(p => p.Id == portfolioId && p.UserId == userId);
        if (existing is null)
        {
            throw new InvalidOperationException("Portfolio wurde nicht gefunden.");
        }
        context.UserPortfolios.Remove(existing);
        await context.SaveChangesAsync();
        return true;
    }
}