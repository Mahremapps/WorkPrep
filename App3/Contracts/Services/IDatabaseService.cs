using App3.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App3.Contracts.Services;

public interface IDatabaseService
{
    Task InitializeDatabaseAsync();
    Task AddTaskAsync(TaskItem task);
    Task UpdateTaskAsync(TaskItem task);
    Task<TaskItem> GetTaskAsync(string taskName);
    Task<List<TaskItem>> GetAllTasksAsync();
    Task ResetAllTasksAsync();
    Task ResetTaskAsync(string taskname);
    Task AddSystemInfoAsync(SystemInfoItem systemInfo);
    Task UpdateSystemInfoSinlgeAsync(string systeminfoitem);
    Task UpdateSystemInfoAsync(SystemInfoItem systemInfo);
    Task<SystemInfoItem> GetSystemInfoAsync();
}
