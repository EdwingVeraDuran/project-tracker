namespace ProjectTracker.Application.Tasks.Requests;

public record DeleteTaskRequest(Guid ProjectId, Guid TaskId);
