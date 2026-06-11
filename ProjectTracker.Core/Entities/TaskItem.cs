using ProjectTracker.Core.Enums;

namespace ProjectTracker.Core.Entities;

public class TaskItem
{
    public Guid TaskId { get; set; }
    public Guid ProjectId { get; set; }
    public string Description { get; set; }
    public TaskItemStatus Status { get; set; }
}