
using CareerClinic.Models;
using CareerClinic.Data;
using Microsoft.EntityFrameworkCore;

namespace CareerClinic.Services;

public class ProfileService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public ProfileService(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // GET: Fetch a profile by ID
    public async Task<UserProfile?> GetProfileAsync(string userId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }

    // ADD: Create a new profile
    public async Task<UserProfile> AddProfileAsync(UserProfile profile)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        context.UserProfiles.Add(profile);

        await context.SaveChangesAsync();

        return profile;
    }

    // UPDATE: Change existing profile data
    public async Task<bool> UpdateProfileAsync(UserProfile updatedProfile)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var existing = await context.UserProfiles
            .FirstOrDefaultAsync(p => p.Id == updatedProfile.Id);

        if (existing is null)
        {
            return false;
        }

        context.Entry(existing)
            .CurrentValues
            .SetValues(updatedProfile);

        await context.SaveChangesAsync();

        return true;
    }
}
