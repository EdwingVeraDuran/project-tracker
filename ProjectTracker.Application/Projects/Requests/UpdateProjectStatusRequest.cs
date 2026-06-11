using ProjectTracker.Core.Enums;

namespace ProjectTracker.ApplicationCore.Projects.Requests;

public record UpdateProjectStatusRequest(Guid ProjectId, ProjectStatus Status);
