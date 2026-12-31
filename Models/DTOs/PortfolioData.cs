namespace CareerClinic.Models.DTOs;

public class PortfolioData
{
    public string Title { get; set; } = "";
    public string TargetRole { get; set; } = "";
    public ICollection<UserEducation> Educations { get; set; } = new List<UserEducation>();
    public ICollection<UserExperience> Experiences { get; set; } = new List<UserExperience>();
    public ICollection<UserProject> Projects { get; set; } = new List<UserProject>();

    public ICollection<UserSkill> Skills { get; set; } = new List<UserSkill>();
    public ICollection<UserCertificate> Certificates { get; set; } = new List<UserCertificate>();
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}