using ProjectTracker.Core.Enums;

namespace ProjectTracker.ApplicationCore.Tasks.Requests;

public record UpdateTaskStatusRequest(Guid ProjectId, Guid TaskId, TaskItemStatus Status);
