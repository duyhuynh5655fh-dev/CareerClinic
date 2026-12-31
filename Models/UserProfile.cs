using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareerClinic.Models;

[Table("user_profiles")]
public class UserProfile
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Vorname { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Nachname { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(50)]
    [Phone]
    public string? Phonenummer { get; set; }

    [MaxLength(255)]
    [Url]
    public string? GithubLink { get; set; }

    [MaxLength(255)]
    [Url]
    public string? LinkedinLink { get; set; }

    [MaxLength(1000)]
    public string? ProfilBeschreibung { get; set; }

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}