using ProjectTracker.ApplicationCore.Common.Dtos;
using ProjectTracker.Core.Entities;

namespace ProjectTracker.ApplicationCore.Common.Mappings;

public static class MappingExtensions
{
    public static ProjectDto ToDto(this Project project)
    {
        return new ProjectDto(
            project.ProjectId,
            project.Name,
            project.Status,
            project.Tasks.Count
            );
    }

    public static TaskItemDto ToDto(this TaskItem taskItem)
    {
        return new TaskItemDto(
            taskItem.TaskId,
            taskItem.Description,
            taskItem.Status
            );
    }

    public static List<ProjectDto> ToDtoList(this IEnumerable<Project> projects)
    {
        return projects.Select(p => p.ToDto()).ToList();
    }

    public static List<TaskItemDto> ToDtoList(this IEnumerable<TaskItem> tasks) =>
        tasks.Select(t => t.ToDto()).ToList();
}