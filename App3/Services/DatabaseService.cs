using App3.Contracts.Services;
using App3.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Windows.Storage;

namespace App3.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            StorageFolder localFolder = ApplicationData.Current.LocalFolder;
            string dbPath = Path.Combine(localFolder.Path, "tasks9.db");
            Debug.WriteLine(dbPath);
            // Ensure the database file is created in the application's base directory
            //string dbPath = Path.Combine(System.AppContext.BaseDirectory, "tasks9.db");
            _connectionString = $"Data Source={dbPath}";
         
            //InitializeDatabaseAsync().Wait();
        }

        public async Task InitializeDatabaseAsync()
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    Debug.WriteLine($"Database initialized at: {DateTime.Now}");

                    // Create Tasks table
                    var createTableCommand = new SqliteCommand(@"
                        CREATE TABLE IF NOT EXISTS Tasks (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            TaskName TEXT,
                            TaskStatus TEXT,
                            TaskOutput TEXT
                        )", connection);
                    await createTableCommand.ExecuteNonQueryAsync();

                    // Create SystemInfo table (updated with SSDModel and SSDSize)
                    var createSystemInfoTableCommand = new SqliteCommand(@"
                        CREATE TABLE IF NOT EXISTS SystemInfo (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            PCName TEXT,
                            PCModel TEXT,
                            PCManufacturer TEXT,
                            PCDomain TEXT,
                            Asset TEXT,
                            SerialNumber TEXT,
                            CPU TEXT,
                            RAM TEXT,
                            SSD TEXT,
                            OSVersion TEXT,
                            OSVersionNumber TEXT,
                            SSDModel TEXT,
                            SSDSize TEXT
                        )", connection);
                    await createSystemInfoTableCommand.ExecuteNonQueryAsync();
                }
            }
            catch (SqliteException ex)
            {
                Debug.WriteLine($"Database initialization error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"An unexpected error occurred during database initialization: {ex.Message}");
            }
        }

        public async Task AddTaskAsync(TaskItem task)
        {
        
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    
                    await connection.OpenAsync();

                    var insertCommand = new SqliteCommand(@"
                    INSERT INTO Tasks (TaskName, TaskStatus, TaskOutput)
                    VALUES (@TaskName, @TaskStatus, @TaskOutput)", connection);
                    //insertCommand.Parameters.AddWithValue("@TaskName", task.TaskName);
                    //insertCommand.Parameters.AddWithValue("@TaskStatus", task.TaskStatus);
                    //insertCommand.Parameters.AddWithValue("@TaskOutput", task.TaskOutput);

                    // Null checks
                    insertCommand.Parameters.AddWithValue("@TaskName", task.TaskName ?? ""); // Use empty string if null
                    insertCommand.Parameters.AddWithValue("@TaskStatus", task.TaskStatus ?? "");
                    insertCommand.Parameters.AddWithValue("@TaskOutput", task.TaskOutput ?? "");

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding task: {ex}");
                // Log the exception details
            }
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();

                var updateCommand = new SqliteCommand(@"
                    UPDATE Tasks SET TaskStatus = @TaskStatus, TaskOutput = @TaskOutput WHERE TaskName = @TaskName", connection);
                updateCommand.Parameters.AddWithValue("@TaskName", task.TaskName);
                updateCommand.Parameters.AddWithValue("@TaskStatus", task.TaskStatus ?? "");
                updateCommand.Parameters.AddWithValue("@TaskOutput", task.TaskOutput ?? "");
                await updateCommand.ExecuteNonQueryAsync();
            }
        }

        public async Task<TaskItem> GetTaskAsync(string taskName)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();

                var selectCommand = new SqliteCommand("SELECT * FROM Tasks WHERE TaskName = @TaskName", connection);
                selectCommand.Parameters.AddWithValue("@TaskName", taskName);

                using (var reader = await selectCommand.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new TaskItem
                        {
                            Id = reader.GetInt32(0),
                            TaskName = reader.GetString(1),
                            TaskStatus = reader.GetString(2),
                            TaskOutput = reader.GetString(3)
                        };
                    }
                }
            }
            return null;
        }

        public async Task<List<TaskItem>> GetAllTasksAsync()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();

                var tasks = new List<TaskItem>();
                var selectCommand = new SqliteCommand("SELECT * FROM Tasks", connection);

                using (var reader = await selectCommand.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        tasks.Add(new TaskItem
                        {
                            Id = reader.GetInt32(0),
                            TaskName = reader.GetString(1),
                            TaskStatus = reader.GetString(2),
                            TaskOutput = reader.GetString(3)
                        });
                    }
                }
                return tasks;
            }
        }
        //reset all tasks
        public async Task ResetAllTasksAsync()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();

                var hasAssetTag = false;
                var assetQuery = new SqliteCommand("SELECT Asset FROM SystemInfo LIMIT 1", connection);
                var assetResult = await assetQuery.ExecuteScalarAsync();
                if (assetResult is string asset)
                {
                    hasAssetTag = !string.IsNullOrWhiteSpace(asset)
                        && !string.Equals(asset, "Asset Tag: ", StringComparison.Ordinal);
                }

                var resetCommand = hasAssetTag
                    ? new SqliteCommand("DELETE FROM Tasks WHERE TaskName <> 'AddAsset'", connection)
                    : new SqliteCommand("DELETE FROM Tasks", connection);

                await resetCommand.ExecuteNonQueryAsync();
            }
        }

        public async Task ResetTaskAsync(string taskname)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();

                var resetCommand = new SqliteCommand("DELETE FROM Tasks WHERE TaskName = @TaskName", connection);
                resetCommand.Parameters.AddWithValue("@TaskName", taskname);

                await resetCommand.ExecuteNonQueryAsync();

            }
        }

        // SystemInfo CRUD operations
        public async Task AddSystemInfoAsync(SystemInfoItem systemInfo)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();
                var insertCommand = new SqliteCommand(@"
                    INSERT INTO SystemInfo (PCName, PCModel, PCManufacturer, PCDomain, Asset, SerialNumber, CPU, RAM, SSD, OSVersion, OSVersionNumber, SSDModel, SSDSize)
                    VALUES (@PCName, @PCModel, @PCManufacturer, @PCDomain, @Asset, @SerialNumber, @CPU, @RAM, @SSD, @OSVersion, @OSVersionNumber, @SSDModel, @SSDSize)", connection);

                insertCommand.Parameters.AddWithValue("@PCName", systemInfo.PCName ?? "");
                insertCommand.Parameters.AddWithValue("@PCModel", systemInfo.PCModel ?? "");
                insertCommand.Parameters.AddWithValue("@PCManufacturer", systemInfo.PCManufacturer ?? "");
                insertCommand.Parameters.AddWithValue("@PCDomain", systemInfo.PCDomain ?? "");
                insertCommand.Parameters.AddWithValue("@Asset", systemInfo.Asset ?? "");
                insertCommand.Parameters.AddWithValue("@SerialNumber", systemInfo.SerialNumber ?? "");
                insertCommand.Parameters.AddWithValue("@CPU", systemInfo.CPU ?? "");
                insertCommand.Parameters.AddWithValue("@RAM", systemInfo.RAM ?? "");
                insertCommand.Parameters.AddWithValue("@SSD", systemInfo.SSD ?? "");
                insertCommand.Parameters.AddWithValue("@OSVersion", systemInfo.OSVersion ?? "");
                insertCommand.Parameters.AddWithValue("@OSVersionNumber", systemInfo.OSVersionNumber ?? "");
                insertCommand.Parameters.AddWithValue("@SSDModel", systemInfo.SSDModel ?? "");
                insertCommand.Parameters.AddWithValue("@SSDSize", systemInfo.SSDSize ?? "");
                await insertCommand.ExecuteNonQueryAsync();
            }
        }
        // update only one item in systeminfo 
        public async Task UpdateSystemInfoSinlgeAsync(string systeminfoitem)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();
                var updateCommand = new SqliteCommand(@"
                    UPDATE SystemInfo SET Asset = @Asset WHERE Id = 1", connection);
                
                updateCommand.Parameters.AddWithValue("@Asset", systeminfoitem ?? "");
                
                await updateCommand.ExecuteNonQueryAsync();
            }
        }
        // end update one item
        public async Task UpdateSystemInfoAsync(SystemInfoItem systemInfo)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();
                var updateCommand = new SqliteCommand(@"
                    UPDATE SystemInfo SET PCName = @PCName, PCModel = @PCModel, PCManufacturer = @PCManufacturer, PCDomain = @PCDomain, Asset = @Asset, SerialNumber = @SerialNumber, CPU = @CPU, RAM = @RAM, SSD = @SSD, OSVersion = @OSVersion, OSVersionNumber = @OSVersionNumber, SSDModel = @SSDModel, SSDSize = @SSDSize WHERE Id = 1", connection);

                updateCommand.Parameters.AddWithValue("@PCName", systemInfo.PCName ?? "");
                updateCommand.Parameters.AddWithValue("@PCModel", systemInfo.PCModel ?? "");
                updateCommand.Parameters.AddWithValue("@PCManufacturer", systemInfo.PCManufacturer ?? "");
                updateCommand.Parameters.AddWithValue("@PCDomain", systemInfo.PCDomain ?? "");
                updateCommand.Parameters.AddWithValue("@Asset", systemInfo.Asset ?? "");
                updateCommand.Parameters.AddWithValue("@SerialNumber", systemInfo.SerialNumber ?? "");
                updateCommand.Parameters.AddWithValue("@CPU", systemInfo.CPU ?? "");
                updateCommand.Parameters.AddWithValue("@RAM", systemInfo.RAM ?? "");
                updateCommand.Parameters.AddWithValue("@SSD", systemInfo.SSD ?? "");
                updateCommand.Parameters.AddWithValue("@OSVersion", systemInfo.OSVersion ?? "");
                updateCommand.Parameters.AddWithValue("@OSVersionNumber", systemInfo.OSVersionNumber ?? "");
                updateCommand.Parameters.AddWithValue("@SSDModel", systemInfo.SSDModel ?? "");
                updateCommand.Parameters.AddWithValue("@SSDSize", systemInfo.SSDSize ?? "");
                await updateCommand.ExecuteNonQueryAsync();
            }
        }

        public async Task<SystemInfoItem> GetSystemInfoAsync()
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // Modified query to get all columns and remove the Id requirement
                    var selectCommand = new SqliteCommand("SELECT Id, PCName, PCModel, PCManufacturer, PCDomain, Asset, SerialNumber, CPU, RAM, SSD, OSVersion, OSVersionNumber, SSDModel, SSDSize FROM SystemInfo LIMIT 1", connection);

                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new SystemInfoItem
                            {
                                Id = reader.GetInt32(0),
                                PCName = reader.GetString(1),
                                PCModel = reader.GetString(2),
                                PCManufacturer = reader.GetString(3),
                                PCDomain = reader.GetString(4),
                                Asset = reader.GetString(5),
                                SerialNumber = reader.GetString(6),
                                CPU = reader.GetString(7),
                                RAM = reader.GetString(8),
                                SSD = reader.GetString(9),
                                OSVersion = reader.GetString(10),
                                OSVersionNumber = reader.GetString(11),
                                SSDModel = reader.IsDBNull(12) ? null : reader.GetString(12), // Handle potential null values
                                SSDSize = reader.IsDBNull(13) ? null : reader.GetString(13) // Handle potential null values
                            };
                        }
                    }
                }
                return null; // Return null if no record is found.
            }
            catch (SqliteException ex)
            {
                Debug.WriteLine($"Database error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"An unexpected error occurred: {ex.Message}");
                return null;
            }
        }

    }
}
