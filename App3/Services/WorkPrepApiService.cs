using System.Collections.Generic;
using RestSharp;

namespace App3.Services;

public class WorkPrepApiService : IWorkPrepApiService
{
    private readonly ServiceDeskClient _serviceDeskClient;

    private static readonly IReadOnlyDictionary<string, string> TechnicianIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Yunus Taganov (HAZ)"] = "48308",
        ["Maksat Atayev (HAZ)"] = "60608"
    };

    private static readonly IReadOnlyDictionary<string, string> EngineerIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Alex Chervyakov (HAZ)"] = "57003",
        ["Mohammad AlNahhas (DXB)"] = "12305",
        ["Ahmed Quddoos (DXB)"] = "47710",
        ["Ahmed Quddoos"] = "47710"
    };

    public WorkPrepApiService(ServiceDeskClient serviceDeskClient)
    {
        _serviceDeskClient = serviceDeskClient;
    }

    public async Task<ApiRequestResult> CreateCorrectOuTaskAsync(string requestNumber, string technicianName, string pcName)
    {
        if (!TechnicianIds.TryGetValue(technicianName, out var techId))
        {
            return new ApiRequestResult(false, "Helpdesk Technician not found.");
        }

        var description = $"Please add to correct OU {pcName} in AD";
        var title = $"Add to correct OU {pcName}";
        var groupId = "2135";
        var inputData = "{\"task\": {\"template\": null,\"percentage_completion\": 0,\"attachments\": [],\"email_before\": \"0\",\"description\": \"" + description + "\",\"title\": \"" + title + "\",\"type\": null,\"additional_cost\": \"0.00\",\"actual_end_time\": null,\"actual_start_time\": null,\"group\": {\"id\": \"" + groupId + "\"},\"owner\": {\"id\": \"" + techId + "\"},\"priority\": null,\"scheduled_end_time\": null,\"tags\": [],\"marked_owner\": null,\"marked_group\": null,\"scheduled_start_time\": null,\"status\": {\"id\": \"1\"}}}";

        var response = await _serviceDeskClient.PostAsync($"requests/{requestNumber}/tasks", inputData);
        return CreateResult(response, response.StatusCode.ToString());
    }

    public async Task<ApiRequestResult> CreateCorrectEcTaskAsync(string requestNumber, string engineerName, string ecLocationName, string pcName)
    {
        if (!EngineerIds.TryGetValue(engineerName, out var engId))
        {
            return new ApiRequestResult(false, "Systems Engineer not found.");
        }

        var groupId = engId != "57003" ? "2137" : "2135";
        var description = $"Please assign {pcName} to EC Server {ecLocationName}";
        var title = $"Assign {pcName} to EC Server {ecLocationName}";
        var inputData = "{\"task\": {\"template\": null,\"percentage_completion\": 0,\"attachments\": [],\"email_before\": \"0\",\"description\": \"" + description + "\",\"title\": \"" + title + "\",\"type\": null,\"additional_cost\": \"0.00\",\"actual_end_time\": null,\"actual_start_time\": null,\"group\": {\"id\": \"" + groupId + "\"},\"owner\": {\"id\": \"" + engId + "\"},\"priority\": null,\"scheduled_end_time\": null,\"tags\": [],\"marked_owner\": null,\"marked_group\": null,\"scheduled_start_time\": null,\"status\": {\"id\": \"1\"}}}";

        var response = await _serviceDeskClient.PostAsync($"requests/{requestNumber}/tasks", inputData);
        var message = response.StatusCode.ToString() == "Created" ? "Created" : response.StatusCode.ToString();
        return CreateResult(response, message);
    }

    private static ApiRequestResult CreateResult(RestResponse response, string message)
    {
        var status = response.StatusCode.ToString();
        if (status != "Created")
        {
            var errorMessage = status == "0" ? "Error" : message;
            return new ApiRequestResult(false, errorMessage);
        }

        return new ApiRequestResult(true, message);
    }
}
