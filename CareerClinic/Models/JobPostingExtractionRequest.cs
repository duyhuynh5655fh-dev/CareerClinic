namespace CareerClinic.Models;

using System.ComponentModel.DataAnnotations;
public class JobPostingExtractionRequest
{
    public string? JdText { get; set; }

    [Url]
    public string? JdUrl { get; set; }
}