using ProjectTracker.Core.Enums;

namespace ProjectTracker.Core.Entities;

public class Project
{
    public Guid ProjectId { get; set; }
    public required string Name { get; set; }
    public ProjectStatus Status { get; set; }

    public List<TaskItem> Tasks { get; set; } = [];
}
