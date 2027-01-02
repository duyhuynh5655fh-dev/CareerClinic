using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using CareerClinic.Models;
using CareerClinic.Services;
using CareerClinic.Models.DTOs;

namespace CareerClinic.Components.Pages.PortfolioPages;
public partial class EditPortfolioModal
{
    [Inject]
    private PortfolioService PortfolioService { get; set; } = null!;

    [Inject]
    private IJSRuntime JS { get; set; } = null!;

    [Parameter]
    public EventCallback OnSaved { get; set; }

    [Parameter]
    public string? UserId { get; set; }

    private bool _isVisible;
    private bool _isSaving;
    private bool _isNew;
    private string _activeTab = "general";
    private string? _errorMessage;
    private bool _showDeleteConfirmation;
    private bool _isDeleting;
    // Store the ID of the portfolio being edited
    private int? _portfolioId;
    private PortfolioData _model = new();

    // Use List<T> internally so we can index and add/remove easily
    private List<UserEducation> _educations = new();
    private List<UserExperience> _experiences = new();
    private List<UserProject> _projects = new();
    private List<UserSkill> _skills = new();
    private List<UserCertificate> _certificates = new();

    public async Task ShowAsync(PortfolioData? PortfolioData, int? portfolioId = null)
    {
        _errorMessage = null;
        _activeTab = "general";
        _showDeleteConfirmation = false;
        _portfolioId = portfolioId;

        if (PortfolioData is null)
        {
            _isNew = true;
            _model = new PortfolioData();
            _educations = new();
            _experiences = new();
            _projects = new();
            _skills = new();
            _certificates = new();
        }
        else
        {
            _isNew = false;
            _model = new PortfolioData
            {
                Title = PortfolioData.Title ?? "",
                TargetRole = PortfolioData.TargetRole ?? "",
                UpdatedAtUtc = PortfolioData.UpdatedAtUtc
            };
            _educations = PortfolioData.Educations?.ToList() ?? new();
            _experiences = PortfolioData.Experiences?.ToList() ?? new();
            _projects = PortfolioData.Projects?.ToList() ?? new();
            _skills = PortfolioData.Skills?.ToList() ?? new();
            _certificates = PortfolioData.Certificates?.ToList() ?? new();
        }

        _isVisible = true;
        await InvokeAsync(StateHasChanged);
    }

    private Task CloseAsync()
    {
        _isVisible = false;
        return Task.CompletedTask;
    }

    private async Task HandleSaveAsync()
    {
        _isSaving = true;
        _errorMessage = null;

        try
        {
            // Sync the lists back into PortfolioData DTO
            _model.Educations = _educations;
            _model.Experiences = _experiences;
            _model.Projects = _projects;
            _model.Skills = _skills;
            _model.Certificates = _certificates;
            _model.UpdatedAtUtc = DateTime.UtcNow;

            if (_isNew)
            {
                if (string.IsNullOrEmpty(UserId))
                {
                    _errorMessage = "Benutzer-ID fehlt.";
                    return;
                }

                await PortfolioService.AddNewPortfolioAsync(UserId, _model);
            }
            else
            {
                // Call your update method here, e.g.:
                // await PortfolioService.UpdatePortfolioAsync(UserId!, _model);
            }

            _isVisible = false;
            await OnSaved.InvokeAsync();
        }
        catch (Exception ex)
        {
            _errorMessage = $"Fehler beim Speichern: {ex.Message}";
        }
        finally
        {
            _isSaving = false;
        }
    }

    // Show delete confirmation
    private void ShowDeleteConfirmation()
    {
        _showDeleteConfirmation = true;
    }

    // Cancel deletion
    private void CancelDelete()
    {
        _showDeleteConfirmation = false;
    }

    // Delete portfolio
    private async Task DeletePortfolioAsync()
    {
        if (_portfolioId is null ||
            string.IsNullOrEmpty(UserId))
            return;

        _isDeleting = true;
        _errorMessage = null;

        try
        {
            await PortfolioService.DeletePortfolioAsync(
                _portfolioId.Value,
                UserId);

            _showDeleteConfirmation = false;
            _isVisible = false;

            await OnSaved.InvokeAsync();
        }
        catch (Exception ex)
        {
            _errorMessage =
                $"Fehler beim Löschen des Portfolios: {ex.Message}";
        }
        finally
        {
            _isDeleting = false;
        }
    }
}