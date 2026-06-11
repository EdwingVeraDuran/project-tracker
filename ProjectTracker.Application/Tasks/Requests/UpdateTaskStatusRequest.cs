using ProjectTracker.Core.Enums;

namespace ProjectTracker.Application.Tasks.Requests;

public record UpdateTaskStatusRequest(Guid ProjectId, Guid TaskId, TaskItemStatus Status);
