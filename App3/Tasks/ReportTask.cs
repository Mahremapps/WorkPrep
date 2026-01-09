using App3.Helpers;

namespace App3.Tasks;

public class ReportTask
{
    public static List<(string TaskName, string Status, string Note)> dynamicTasks = [];
    
    public async Task<ReportResult> RunAsync(List<Models.TaskItem> tasks, Models.SystemInfoItem systemInfo)
    {
        foreach (var task in tasks)
        {
            if (task.TaskStatus != "Done")
            {
                dynamicTasks.Add((task.TaskName, task.TaskStatus, task.TaskOutput));
            }
        }

        var reportHelper = new ReportHelper();
        return await reportHelper.RunReportCommandAsync(dynamicTasks, tasks.Count, systemInfo);
    }
}