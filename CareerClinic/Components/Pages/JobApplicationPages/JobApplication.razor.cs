namespace CareerClinic.Components.Pages.JobApplicationPages;

using Microsoft.AspNetCore.Components;

public partial class JobApplication : ComponentBase
{
    public bool IsCrawling { get; set; } = false;
    public bool IsCreatingContext { get; set; } = false;
    public bool IsHidingSensitiveData { get; set; } = false;
    public bool IsCreatingJobApplication { get; set; } = false;
    public bool IsReviewingJobApplication { get; set; } = false;
    protected override void OnInitialized()
    {
        base.OnInitialized();
        // Additional initialization logic can be added here if needed
    }
}