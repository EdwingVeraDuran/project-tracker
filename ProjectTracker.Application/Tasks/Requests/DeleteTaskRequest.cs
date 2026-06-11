namespace ProjectTracker.ApplicationCore.Tasks.Requests;

public record DeleteTaskRequest(Guid ProjectId, Guid TaskId);
