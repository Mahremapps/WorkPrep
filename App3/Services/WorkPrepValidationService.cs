using App3.Helpers;

namespace App3.Services;

public class WorkPrepValidationService : IWorkPrepValidationService
{
    public string? ValidateAssetTag(string? assetTag)
    {
        return ValidationHelpers.ValidateAssetTag(assetTag);
    }

    public string? ValidateUsernames(string? usernames)
    {
        return ValidationHelpers.ValidateUsernames(usernames);
    }

    public string? ValidateCorrectOuRequest(string? requestNumber, string? selectedTechName)
    {
        if (string.IsNullOrEmpty(requestNumber)
            || requestNumber.Length is < 5 or > 6
            || string.IsNullOrEmpty(selectedTechName)
            || !requestNumber.All(char.IsDigit))
        {
            return "Please make sure you choose Technician and fill request number";
        }

        return null;
    }

    public string? ValidateCorrectEcRequest(string? requestNumber, string? selectedEngName, string? selectedEcLocName)
    {
        if (string.IsNullOrEmpty(requestNumber)
            || requestNumber.Length is < 5 or > 6
            || string.IsNullOrEmpty(selectedEngName)
            || string.IsNullOrEmpty(selectedEcLocName)
            || !requestNumber.All(char.IsDigit))
        {
            return "Please make sure you choose Engineer, EC Location and fill request number";
        }

        return null;
    }
}
