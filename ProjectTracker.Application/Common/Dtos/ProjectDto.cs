using ProjectTracker.Core.Enums;

namespace ProjectTracker.ApplicationCore.Common.Dtos;

public record ProjectDto(Guid Id, string Name, ProjectStatus Status, int TaskCount);
