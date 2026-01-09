namespace App3.Services;

public interface IWorkPrepValidationService
{
    string? ValidateAssetTag(string? assetTag);
    string? ValidateUsernames(string? usernames);
    string? ValidateCorrectOuRequest(string? requestNumber, string? selectedTechName);
    string? ValidateCorrectEcRequest(string? requestNumber, string? selectedEngName, string? selectedEcLocName);
}
