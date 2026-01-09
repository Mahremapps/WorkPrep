# WorkPrep

#### Video Demo:  <URL HERE>

## Project Title

WorkPrep — Post-deployment IT Support Automation (WinUI 3 / .NET)

WorkPrep is a .NET 9 application that prepares and organizes work-related data and workflows. The project follows a layered Clean Architecture (Onion) approach to separate concerns, improve testability, and make the codebase maintainable and extensible.

## Description

WorkPrep is a desktop application written in C# using WinUI 3 that automates post-deployment tasks for corporate Windows machines. The app was created to support an IT helpdesk team performing tasks after an operating system image is applied to new or re-imaged endpoints. WorkPrep centralizes and automates common steps such as enabling Wake-on-LAN, applying asset tags, adding technicians to the local Administrators group, and installing the ManageEngine Endpoint Central (agent), which in turn installs other security and management software.

The app also collects and displays inventory information for each machine, including computer name, SSD capacity, RAM size, domain membership, serial number, and asset tag. Tasks are implemented as asynchronous operations, coordinated through an MVVM architecture so the UI remains responsive while background operations run. A lightweight local SQLite database backs task records, and a task repository abstracts persistence for testability.

## Features

- Enable Wake-on-LAN on target machines
- Add or update asset tag
- Add technicians to local Administrators group
- Install ManageEngine Endpoint Central agent and trigger downstream installs
- Collect and display hardware and system details (PC name, SSD size, RAM, domain, serial, asset tag)
- Task scheduling and history persisted in SQLite
- Asynchronous task execution with progress and logging

## Technologies and Tools

- Language: C# (.NET family)
- UI: WinUI 3 (Windows App SDK) using Template Studio and WinUI 3 Gallery templates
- Architecture: MVVM (Model-View-ViewModel)
- Data store: SQLite (local file for task records/history)
- IDE: Microsoft Visual Studio 2022
- Target SDKs and runtimes: Windows 11 SDK (10.0.26100.7175), Windows 10 SDK (10.0.19041.0), .NET SDK (project targets .NET 9 for cross-project standards), .NET 9 runtime present for compatibility where needed
- Build tools and packages: MSBuild, NuGet, Windows Universal C Runtime

## Development Environment Details

The app was developed in Visual Studio 2022 with the following workloads/components installed:

- .NET desktop development
- WinUI application development
- Windows 11 SDK and Windows 10 SDK (as noted above)
- MSBuild and NuGet package manager
- .NET SDK and runtimes

Templates and reference components used to accelerate development:

- Windows UI 3: Template Studio (project skeleton)
- WinUI 3 Gallery (controls and UI patterns)

Using these official templates reduced boilerplate and let development focus on business logic and integrations.

## Architecture

The project follows a layered MVVM architecture and Clean Architecture principles where appropriate. Responsibilities are separated into Presentation (Views, ViewModels), Application/Services (task orchestration), Domain (models and business rules), and Infrastructure (SQLite persistence, installers, system APIs).
 
graph LR
    Presentation["Presentation\n(WinUI 3 Views / ViewModels)"] --> Application["Application\n(Task Services / Orchestrators)"]
    Application --> Domain["Domain\n(Models / Business Rules)"]
    Domain --> Infrastructure["Infrastructure\n(SQLite / Installer Wrappers / System APIs)"]
    Infrastructure --> Domain["Infrastructure -> Domain (callbacks / events)"]
    Application --> Tests["Tests\n(Unit / Integration)"]

**Notes:**
- ViewModels expose async commands and observable properties to the Views.
- Services perform system-level operations (registry, WOL packets, local group modifications, process installers) behind interfaces so they can be mocked for tests.
- The task repository abstracts SQLite access and provides a consistent interface for storing task metadata and results.

## Project Layout

- `src/` - Main application projects (Presentation, Application, Domain, Infrastructure)
- `tests/` - Test projects (unit and integration tests)
- `build/` - Build scripts and CI configuration
- `.editorconfig` - Coding and style rules used by the team (see Coding standards below)
- `CONTRIBUTING.md` - Contribution guidelines

## Files You Wrote (High Level)

- `src/Presentation/` — WinUI 3 views and XAML pages, associated ViewModels
- `src/Application/` — Task orchestration services, command handlers, DTOs
- `src/Domain/` — Domain models (Task, MachineInfo, AssetTag, etc.) and domain services
- `src/Infrastructure/` — SQLite repository implementation, installer helpers, system API wrappers
- `src/Tests/` — Unit tests for ViewModels, services, and repository using mocks

If you prefer, replace these paths and filenames with the exact files you created in the repository before submitting. The README should describe what each file you wrote contains and why you organized code that way.

## Design Decisions and Trade-offs

- MVVM was chosen to keep UI code thin and test ViewModel logic independently.
- Template Studio and WinUI 3 Gallery were used to reduce UI boilerplate and follow platform conventions.
- SQLite was selected for its simplicity and ease of shipping with a desktop app versus a full server database.
- Many tasks require elevated privileges; the app either requests elevation for those operations or provides clear instructions when elevation is required. For production deployment, consider a signed installer and proper privilege escalation strategy.

## Building and Running

1. Clone the repository

   git clone https://github.com/Mahremapps/WorkPrep.git
   cd WorkPrep

2. Restore dependencies

   dotnet restore

3. Build the solution in Release configuration

   dotnet build --configuration Release

4. Run (from Visual Studio 2022 or command line). Example:

   dotnet run --project src/Presentation/YourWinUiProject

Note: Running and deploying WinUI 3 apps typically requires Visual Studio or an MSIX installer for full functionality on end machines.

## Coding Standards

Follow the repository's `.editorconfig` for formatting and style rules (braces, spacing, var usage). The project conforms to .NET 9 targeting across projects where applicable.

## Contributing

See `CONTRIBUTING.md` for contribution guidelines. If it is missing, open an issue to request contribution rules.

## License

Add your license details here (for example, MIT). Add a `LICENSE` file to the repository if appropriate.

## Contact

For questions, open an issue in the repository or contact the maintainers listed in project settings.
