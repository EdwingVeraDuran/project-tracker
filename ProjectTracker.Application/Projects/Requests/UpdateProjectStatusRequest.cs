using ProjectTracker.Core.Enums;

namespace ProjectTracker.Application.Projects.Requests;

public record UpdateProjectStatusRequest(Guid ProjectId, ProjectStatus Status);
