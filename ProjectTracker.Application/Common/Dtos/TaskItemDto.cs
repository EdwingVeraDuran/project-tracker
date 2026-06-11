using ProjectTracker.Core.Enums;

namespace ProjectTracker.ApplicationCore.Common.Dtos;

public record TaskItemDto(Guid TaskId, string Description, TaskItemStatus Status);