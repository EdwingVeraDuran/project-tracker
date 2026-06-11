namespace ProjectTracker.ApplicationCore.Tasks.Requests;

public record CreateTaskRequest(Guid ProjectId, string Description);
