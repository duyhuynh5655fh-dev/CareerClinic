namespace CareerClinic.Services.JobApplication.Extraction;

using CareerClinic.Models;
using CareerClinic.Models.DTOs;

/*
 * This interface defines a service for extracting job posting information from either a URL or pasted text.
 * Implementations of this interface should handle the logic for crawling job postings and parsing them into structured data.
 */
public interface IJobExtractionService
{
    Task<JobPostingDto?> ExtractJobPostingAsync(
        JobPostingExtractionRequest request,
        CancellationToken ct = default);
}