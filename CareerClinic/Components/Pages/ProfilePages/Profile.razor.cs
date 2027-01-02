using System.Security.Claims;
using CareerClinic.Models;
using CareerClinic.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace CareerClinic.Components.Pages.ProfilePages;
public partial class Profile
{
    [Inject]
    private ProfileService ProfileService { get; set; } = null!;

    [Inject]
    private AuthenticationStateProvider AuthStateProvider { get; set; } = null!;


    // Profile Data
    private UserProfile? ProfileData { get; set; }

    private string? CurrentUserId { get; set; }


    // Loading State
    private bool IsLoading { get; set; } = true;


    // Messages
    private string? ErrorMessage { get; set; }

    private string? SuccessMessage { get; set; }


    // Edit Profile Modal Component
    private EditProfileModal? _editProfileModal;


    // Initialize Component
    protected override async Task OnInitializedAsync()
    {
        try
        {
            var authState =
                await AuthStateProvider.GetAuthenticationStateAsync();

            CurrentUserId =
                authState.User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            await LoadProfileAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Fehler beim Initialisieren des Profils: {ex.Message}";

            IsLoading = false;
        }
    }


    // Load Profile
    private async Task LoadProfileAsync()
    {
        IsLoading = true;
        try
        {
            if (string.IsNullOrEmpty(CurrentUserId))
            {
                ErrorMessage =
                    "Benutzer ist nicht angemeldet.";

                return;
            }

            ProfileData =
                await ProfileService.GetProfileAsync(CurrentUserId);
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Fehler beim Laden des Profils: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }


    // Open Edit Profile Modal
    private async Task OpenEditModalAsync()
    {
        ErrorMessage = null;
        SuccessMessage = null;

        if (_editProfileModal is not null)
        {
            await _editProfileModal.ShowAsync(ProfileData);
        }
    }


    // Reload Profile After Successful Save
    private async Task ReloadProfileAsync()
    {
        SuccessMessage = null;
        ErrorMessage = null;

        await LoadProfileAsync();

        if (string.IsNullOrEmpty(ErrorMessage))
        {
            SuccessMessage =
                "Profil erfolgreich gespeichert!";
        }
    }


    // Get User Initials
    private static string GetInitials(
        string? firstName,
        string? lastName)
    {
        var first =
            string.IsNullOrWhiteSpace(firstName)
                ? ""
                : firstName.Trim()[0].ToString().ToUpper();

        var last =
            string.IsNullOrWhiteSpace(lastName)
                ? ""
                : lastName.Trim()[0].ToString().ToUpper();

        var initials = $"{first}{last}";

        return string.IsNullOrEmpty(initials)
            ? "?"
            : initials;
    }


    // Format URL Display
    private static string FormatUrlDisplay(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return string.Empty;
        }

        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return (uri.Host + uri.AbsolutePath).TrimEnd('/');
        }

        return url;
    }
}
