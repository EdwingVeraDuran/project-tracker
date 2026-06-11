using ProjectTracker.Core.Enums;

namespace ProjectTracker.Application.Common.Dtos;

public record TaskItemDto(Guid TaskId, string Description, TaskItemStatus Status);