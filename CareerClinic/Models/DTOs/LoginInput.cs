using System.ComponentModel.DataAnnotations;

namespace CareerClinic.Models.DTOs;

public class LoginInput
{
    [Required(ErrorMessage = "E-Mail ist erforderlich.")]
    [EmailAddress(ErrorMessage = "Ungültige E-Mail-Adresse.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Passwort ist erforderlich.")]
    public string Password { get; set; } = "";
    public bool RememberMe { get; set; }
}