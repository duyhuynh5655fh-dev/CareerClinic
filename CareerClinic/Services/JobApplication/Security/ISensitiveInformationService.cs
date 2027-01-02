namespace CareerClinic.Services.JobApplication;


/*
 * This interface defines a service for handling sensitive information related to a user.
 * Implementations of this interface should provide methods to retrieve and return sensitive data.
 */
public interface ISensitiveInformationService
{
    Task<string> GetSensitiveInformationAsync(string userId, CancellationToken ct = default);
}