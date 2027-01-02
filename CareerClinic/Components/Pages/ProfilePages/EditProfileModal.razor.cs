using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using CareerClinic.Models;
using CareerClinic.Services;

namespace CareerClinic.Components.Pages.ProfilePages;

public partial class EditProfileModal : IAsyncDisposable
{
    [Inject]
    private ProfileService ProfileService { get; set; } = null!;

    [Inject]
    private IJSRuntime JS { get; set; } = null!;

    [Parameter]
    public UserProfile? ProfileData { get; set; }

    [Parameter]
    public EventCallback OnSaved { get; set; }

    private UserProfile EditProfile { get; set; } = new();

    private ElementReference _profileModalElement;
    private IJSObjectReference? _modalModule;

    private bool IsSaving { get; set; }
    private bool IsNewProfile { get; set; }

    private string? ErrorMessage { get; set; }


    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _modalModule = await JS.InvokeAsync<IJSObjectReference>(
                "import",
                "./lib/bootstrap/dist/js/profile-modal.js");
        }
    }


    // Open Modal
    public async Task ShowAsync(UserProfile? profile)
    {
        ProfileData = profile;
        IsNewProfile = profile is null;

        ErrorMessage = null;

        EditProfile = profile is null
            ? new UserProfile()
            : new UserProfile
            {
                Id = profile.Id,
                UserId = profile.UserId,
                Vorname = profile.Vorname,
                Nachname = profile.Nachname,
                Email = profile.Email,
                Phonenummer = profile.Phonenummer,
                GithubLink = profile.GithubLink,
                LinkedinLink = profile.LinkedinLink,
                ProfilBeschreibung = profile.ProfilBeschreibung
            };

        if (_modalModule is null)
        {
            throw new InvalidOperationException(
                "Profile modal JavaScript module is not initialized.");
        }

        if (_modalModule is not null)
        {
            await _modalModule.InvokeVoidAsync(
                "show",
                _profileModalElement);
        }
    }


    // Close Modal
    private async Task CancelAsync()
    {
        if (IsSaving)
            return;

        ErrorMessage = null;

        if (_modalModule is not null)
        {
            await _modalModule.InvokeVoidAsync(
                "hide",
                _profileModalElement);
        }
    }


    // Save Profile
    private async Task SaveAsync()
    {
        IsSaving = true;
        ErrorMessage = null;

        try
        {
            if (IsNewProfile)
            {
                await ProfileService.AddProfileAsync(EditProfile);
            }
            else
            {
                await ProfileService.UpdateProfileAsync(EditProfile);
            }

            // Notify parent component
            await OnSaved.InvokeAsync();

            // Close Modal
            if (_modalModule is not null)
            {
                await _modalModule.InvokeVoidAsync(
                    "hide",
                    _profileModalElement);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Fehler beim Speichern: {ex.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }


    public async ValueTask DisposeAsync()
    {
        if (_modalModule is not null)
        {
            try
            {
                await _modalModule.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // Blazor Server connection disconnected
            }
        }
    }
}
