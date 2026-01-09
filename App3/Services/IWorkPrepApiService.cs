namespace App3.Services;

public interface IWorkPrepApiService
{
    Task<ApiRequestResult> CreateCorrectOuTaskAsync(string requestNumber, string technicianName, string pcName);
    Task<ApiRequestResult> CreateCorrectEcTaskAsync(string requestNumber, string engineerName, string ecLocationName, string pcName);
}
