namespace CareerClinic.Models.DTOs;

public class JobPostingDto
{
    public string? CompanyName { get; set; }
    public string? CompanyLocation { get; set; }
    public string? JobTitle { get; set; }
    public string? JobDescription { get; set; }
    public string? EmploymentType { get; set; }
    public string? WorkLocation { get; set; }
    public string? WorkMode { get; set; }
    public string? SeniorityLevel { get; set; }
    public List<string> Responsibilities { get; set; } = [];
    public List<string> RequiredSkills { get; set; } = [];
    public List<string> PreferredSkills { get; set; } = [];
    public List<string> Qualifications { get; set; } = [];
}