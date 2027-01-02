using System.ComponentModel.DataAnnotations;

namespace CareerClinic.Models.DTOs;

public class RegisterInput
{
    [Required(ErrorMessage = "Vorname ist erforderlich.")]
    [StringLength(50)]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Nachname ist erforderlich.")]
    [StringLength(50)]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "E-Mail ist erforderlich.")]
    [EmailAddress(ErrorMessage = "Ungültige E-Mail-Adresse.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Passwort ist erforderlich.")]
    [MinLength(8, ErrorMessage = "Das Passwort muss mindestens 8 Zeichen enthalten.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Bitte bestätigen Sie Ihr Passwort.")]
    [Compare(nameof(Password), ErrorMessage = "Die Passwörter stimmen nicht überein.")]
    public string ConfirmPassword { get; set; } = "";
}