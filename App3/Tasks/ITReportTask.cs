using App3.Helpers;

namespace App3.Tasks;

public class ITReportTask
{
    public async Task<ITReportResult> RunAsync(Models.SystemInfoItem systemInfo, Dictionary<string, string[]> newDict, string notescomment)
    {
        var iTReportHelper = new ITReportHelper();
        return await iTReportHelper.RunITReportCommandAsync(systemInfo, newDict, notescomment);
    }
}