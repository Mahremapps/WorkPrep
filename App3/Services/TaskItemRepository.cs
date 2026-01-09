using App3.Contracts.Services;
using App3.Models;

namespace App3.Services;

public class TaskRepository
{
    private readonly IDatabaseService _databaseService;

    public TaskRepository(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task AddTaskAsync(TaskItem task)
    {
        Console.WriteLine("Initializing add to database...");
        await _databaseService.AddTaskAsync(task);
        Console.WriteLine("Add to database...finished");
    }

    public async Task UpdateTaskAsync(TaskItem task)
    {
        await _databaseService.UpdateTaskAsync(task);
    }

    public async Task<TaskItem> GetTaskAsync(string taskName)
    {
        return await _databaseService.GetTaskAsync(taskName);
    }

    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        return await _databaseService.GetAllTasksAsync();
    }
    public async Task ResetAllTasksAsync()
    {
        await _databaseService.ResetAllTasksAsync();
    }

    public async Task ResetTaskAsync(string taskName)
    {
        await _databaseService.ResetTaskAsync(taskName);
    }

    public async Task UpdateSystemInfoSingleAsync(string systeminfoitem)
    {
        await _databaseService.UpdateSystemInfoSinlgeAsync(systeminfoitem);
    }

    public async Task<SystemInfoItem> GetSystemInfoAsync()
    {
        return await _databaseService.GetSystemInfoAsync();
    }

    public async Task UpdateSystemInfoAsync(SystemInfoItem systemInfo)
    {
        if (systemInfo.Id == 0)
        {
            await _databaseService.AddSystemInfoAsync(systemInfo);
        }
        else
        {
            await _databaseService.UpdateSystemInfoAsync(systemInfo);
        }
    }

}
