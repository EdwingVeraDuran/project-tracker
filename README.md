# ProjectTracker

Aplicación de seguimiento de proyectos y tareas con interfaz CLI (Spectre.Console) y UI (Avalonia).

## Estructura del Proyecto

```
ProjectTracker/
├── ProjectTracker.sln
├── ProjectTracker.Core/                  # Entidades de dominio, interfaces, enums
│   ├── ProjectTracker.Core.csproj
│   ├── Entities/
│   │   ├── Project.cs
│   │   └── TaskItem.cs
│   ├── Enums/
│   │   └── ProjectStatus.cs
│   └── Interfaces/
│       └── IProjectRepository.cs
│
├── ProjectTracker.Application/           # Casos de uso, DTOs, servicios de aplicación
│   ├── ProjectTracker.Application.csproj
│   ├── Common/
│   │   └── ...
│   ├── Projects/
│   │   ├── CreateProject.cs
│   │   ├── GetProjects.cs
│   │   └── ...
│   └── Tasks/
│       └── ...
│
├── ProjectTracker.Infrastructure/        # Implementaciones concretas (DB, APIs, etc.)
│   ├── ProjectTracker.Infrastructure.csproj
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   └── Repositories/
│   │       └── ProjectRepository.cs
│   └── DependencyInjection.cs
│
├── ProjectTracker.CLI/                   # CLI con Spectre.Console
│   ├── ProjectTracker.CLI.csproj
│   ├── Program.cs
│   └── Commands/
│       ├── ListProjectsCommand.cs
│       └── CreateProjectCommand.cs
│
└── ProjectTracker.UI/                    # UI con Avalonia
    ├── ProjectTracker.UI.csproj
    ├── Program.cs
    ├── App.axaml
    ├── App.axaml.cs
    ├── MainWindow.axaml
    ├── MainWindow.axaml.cs
    ├── ViewModels/
    │   ├── MainViewModel.cs
    │   └── ProjectListViewModel.cs
    └── Views/
        └── ...
```

## Stack Tecnológico

- **.NET 10.0** — target unificado para todos los proyectos
- **Core** — Librería de clases con entidades de dominio
- **Application** — Librería de clases con casos de uso
- **Infrastructure** — Entity Framework Core + SQLite
- **CLI** — Spectre.Console + Microsoft.Extensions.Hosting
- **UI** — Avalonia + Avalonia.ReactiveUI (MVVM)

## Dependencias entre proyectos

```
UI ───┐
       ├──> Application ──> Core
CLI ──┘
              │
              v
       Infrastructure ──> Application
```
