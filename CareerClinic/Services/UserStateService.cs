using System.Security.Claims;
using CareerClinic.Models;
using Microsoft.AspNetCore.Components.Authorization;

namespace CareerClinic.Services;

public class UserStateService
{
    private readonly ProfileService _profileService;
    private readonly AuthenticationStateProvider _authStateProvider;

    public UserProfile? CurrentProfile { get; private set; }
    public event Action? OnProfileChanged;

    public UserStateService(ProfileService profileService, AuthenticationStateProvider authStateProvider)
    {
        _profileService = profileService;
        _authStateProvider = authStateProvider;
    }

    public async Task LoadCurrentUserProfileAsync(bool forceRefresh = false)
    {
        if (CurrentProfile is not null && !forceRefresh)
        {
            return; // Schon geladen, kein erneuter DB-Call nötig
        }

        var authState = await _authStateProvider.GetAuthenticationStateAsync();
        var userId = authState.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!string.IsNullOrEmpty(userId))
        {
            CurrentProfile = await _profileService.GetProfileAsync(userId);
            NotifyStateChanged();
        }
    }

    public void UpdateProfile(UserProfile updatedProfile)
    {
        CurrentProfile = updatedProfile;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnProfileChanged?.Invoke();
}