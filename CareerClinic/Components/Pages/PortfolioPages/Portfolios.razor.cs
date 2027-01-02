using System.Security.Claims;
using CareerClinic.Models;
using CareerClinic.Services;
using CareerClinic.Models.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace CareerClinic.Components.Pages.PortfolioPages;

public partial class Portfolios
{
    [Inject]
    private PortfolioService PortfolioService { get; set; } = null!;

    [Inject]
    private AuthenticationStateProvider AuthStateProvider { get; set; } = null!;

    // Portfolio Data
    private ICollection<UserPortfolio>? PortfolioData { get; set; }

    public PortfolioData? EditedPortfolioData { get; set; } = null;

    private string? CurrentUserId { get; set; }


    // Loading State
    private bool IsLoading { get; set; } = true;


    // Messages
    private string? ErrorMessage { get; set; }

    private string? SuccessMessage { get; set; }

    // Edit Profile Modal Component
    private EditPortfolioModal? _editPortfolioModal;


    // Initialize Component
    protected override async Task OnInitializedAsync()
    {
        try
        {
            var authState = await AuthStateProvider.GetAuthenticationStateAsync();

            CurrentUserId = authState.User.FindFirstValue(ClaimTypes.NameIdentifier);

            await LoadPortfoliosAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Fehler beim Initialisieren des Profils: {ex.Message}";

            IsLoading = false;
        }
    }


    // Load Profile
    private async Task LoadPortfoliosAsync()
    {
        IsLoading = true;
        try
        {
            if (string.IsNullOrEmpty(CurrentUserId))
            {
                ErrorMessage = "Benutzer ist nicht angemeldet.";
                return;
            }

            PortfolioData = await PortfolioService.GetPortfoliosAsync(CurrentUserId);

            // Debugging output
            Console.WriteLine($"Current User ID: {CurrentUserId}");
            Console.WriteLine($"Portfolios found: {PortfolioData?.Count ?? 0}");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Fehler beim Laden des Profils: {ex.Message}";
            // Debugging output
            Console.WriteLine(ex);
        }
        finally
        {
            IsLoading = false;
        }
    }

    // Open Edit Portfolio Modal
    private async Task OpenEditModalAsync(int? portfolioId = null)
    {
        // Debugging output
        Console.WriteLine("OpenEditModalAsync called");

        Console.WriteLine($"Modal reference is null: {_editPortfolioModal is null}");

        if (_editPortfolioModal is null) return;

        ErrorMessage = null;
        SuccessMessage = null;

        UserPortfolio? chosenPortfolio = PortfolioData?.FirstOrDefault(p => p.Id == portfolioId);

        if (chosenPortfolio is null)
        {
            // New portfolio
            await _editPortfolioModal.ShowAsync(null);
            return;
        }

        // Existing portfolio
        EditedPortfolioData = new PortfolioData
        {
            Title = chosenPortfolio.Title,
            TargetRole = chosenPortfolio.TargetRole,
            Educations = chosenPortfolio.Educations,
            Experiences = chosenPortfolio.Experiences,
            Projects = chosenPortfolio.Projects,
            Skills = chosenPortfolio.Skills,
            Certificates = chosenPortfolio.Certificates,
            UpdatedAtUtc = chosenPortfolio.UpdatedAtUtc
        };

        await _editPortfolioModal.ShowAsync(EditedPortfolioData,chosenPortfolio.Id);
    }

    // Reload Portfolio After Successful Save
    private async Task ReloadPortfolioAsync()
    {
        SuccessMessage = null;
        ErrorMessage = null;

        await LoadPortfoliosAsync();

        if (string.IsNullOrEmpty(ErrorMessage))
        {
            SuccessMessage =
                "Portfolio erfolgreich gespeichert!";
        }
    }
}
