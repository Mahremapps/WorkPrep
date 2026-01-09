# WorkPrep

#### Video Demo: https://www.youtube.com/watch?v=S4sxs4znHIM

## Project Title

WorkPrep — Post-deployment IT Support Automation (WinUI 3 / .NET)

## Overview

WorkPrep is a WinUI 3 desktop application built with the Windows App SDK using Template Studio. It follows an MVVM architecture with dependency injection and background services to execute workstation preparation tasks (PowerShell/CCTK commands, Active Directory tasks, and REST API calls) and to persist task status/results in a local SQLite database.

## Windows Support

The MSIX manifest targets:

- **Windows 10+ desktop**: `MinVersion="10.0.17763.0"`, `MaxVersionTested="10.0.19041.0"`.
- **Windows Universal/Desktop**: see `Package.appxmanifest` for TargetDeviceFamily entries.

## Technology Stack

- **UI Framework**: WinUI 3 (Windows App SDK).
- **MVVM**: CommunityToolkit.Mvvm (ObservableObject/RelayCommand).
- **DI/Hosting**: Microsoft.Extensions.Hosting + built-in service container.
- **Local Storage**: SQLite (`Microsoft.Data.Sqlite`), with task and system info tables.
- **Automation**: Microsoft.PowerShell.SDK for PowerShell execution.
- **REST**: RestSharp for ServiceDesk API calls.
- **Utilities**: WinUIEx, Xaml Behaviors, System.Management/DirectoryServices.

## High-Level Architecture

```
App.xaml.cs
 └─ Host + DI container
     ├─ ActivationService
     │   └─ ShellPage/MainPage + NavigationService
     ├─ Services
     │   ├─ TaskRepository (persistence)
     │   ├─ DatabaseService (SQLite)
     │   ├─ PowerShell/CCTK task runners
     │   └─ AppNotificationService
     └─ ViewModels (WorkPrep, Settings, etc.)
```

## Key Components

### App Startup & Activation

- `App.xaml.cs` builds the Host, registers services, and delegates startup to `IActivationService`.
- `ActivationService` and handlers resolve the initial window (Shell + Navigation).
- Notifications are initialized at startup via `IAppNotificationService`.

### Dependency Injection

Services and ViewModels are registered in `App.xaml.cs`. ViewModels receive dependencies via constructor injection. This keeps UI logic thin and testable.

### Data Layer (SQLite)

- **DatabaseService** manages SQLite connection and tables.
- **TaskRepository** performs CRUD for task states and system information.
- Tables: `Tasks`, `SystemInfo`.

### WorkPrep Workflow

The main workflow lives in `WorkPrepViewModel` and uses task runners in `App3/Tasks`:

1. User executes a task (e.g., Check TPM, Set TRL, Add Asset).
2. The ViewModel calls a task runner (PowerShell/CCTK or REST).
3. Results are persisted via `TaskRepository`.
4. UI updates the task list, progress, and status icons.

### External Integrations

- **PowerShell/CCTK**: executed via task classes in `App3/Tasks`.
- **ServiceDesk API**: used for request/task creation in OU/EC workflows.

## Project Structure

```
App3/
  Activation/        Activation handlers and activation service
  Contracts/         Interfaces for services
  Helpers/           Resource localization, utilities
  Models/            Task/SystemInfo models
  Services/          App services (DB, settings, notifications, etc.)
  Tasks/             PowerShell/CCTK task runners
  ViewModels/        MVVM ViewModels (WorkPrep, Settings, etc.)
  Views/             XAML pages
```

## Configuration

- `appsettings.json`: configuration (options are bound in `App.xaml.cs`).
- `Package.appxmanifest`: MSIX identity and Windows target versions.

## Build & Run (Visual Studio)

1. Open `App3.sln` in Visual Studio 2022.
2. Restore NuGet packages.
3. Set `App3` as startup project.
4. Run with a Windows 10+ SDK installed (Windows App SDK/WinUI 3).
