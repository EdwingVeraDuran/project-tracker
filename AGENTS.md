# ProjectTracker — AGENTS.md

## What this is

.NET 10 clean-architecture project (Core / Application / Infrastructure).
UI (Avalonia + ReactiveUI) project is implemented. CLI (Spectre.Console) is
planned but not yet started.

## Build

```bash
dotnet build
```
No custom scripts, no codegen step.

## Architecture

- `Core` — domain entities, enums, repository interfaces.
- `Application` (namespace `ApplicationCore`) — service classes, FluentValidation
  validators, DTO records, mapping extensions. References Core only.
- `Infrastructure` — EF Core + SQLite. Contains AppDbContext, repository
  implementations, and DI registration (`AddInfrastructure`).
- `Application` — also has `AddApplication` DI extension that registers
  services and FluentValidation validators from the assembly.

Both service layers (ProjectService, TaskService) are fully implemented.

NuGet: FluentValidation 12.1.1, EF Core Sqlite 10.0.8, EF Core Design 10.0.9,
Microsoft.Extensions.DependencyInjection 10.0.8.

## Current limitations

- No test projects, no CI/CD.
