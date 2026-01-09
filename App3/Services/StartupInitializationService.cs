using App3.Contracts.Services;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace App3.Services;

public class StartupInitializationService : IStartupInitializationService
{
    private readonly IDatabaseService _databaseService;
    private readonly ISystemInfoCollector _systemInfoCollector;
    private readonly TaskRepository _taskRepository;

    public StartupInitializationService(
        IDatabaseService databaseService,
        ISystemInfoCollector systemInfoCollector,
        TaskRepository taskRepository)
    {
        _databaseService = databaseService;
        _systemInfoCollector = systemInfoCollector;
        _taskRepository = taskRepository;
    }

    public async Task InitializeAsync()
    {
        try
        {
            Debug.WriteLine("Initializing database...");
            await _databaseService.InitializeDatabaseAsync();
            Debug.WriteLine("Database initialized successfully.");

            Debug.WriteLine("Initializing System Info");
            var collectedSystemInfo = await _systemInfoCollector.CollectAsync();
            if (collectedSystemInfo != null)
            {
                var existingSystemInfo = await _taskRepository.GetSystemInfoAsync();
                if (existingSystemInfo != null)
                {
                    collectedSystemInfo.Id = existingSystemInfo.Id;
                }

                await _taskRepository.UpdateSystemInfoAsync(collectedSystemInfo);
                Debug.WriteLine("System Info Initialized");
            }
            else
            {
                Debug.WriteLine("System Info collection failed.");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Database initialization failed: {ex.Message}");
        }
    }
}
