namespace ProjectTracker.Application.Tasks.Requests;

public record CreateTaskRequest(Guid ProjectId, string Description);
