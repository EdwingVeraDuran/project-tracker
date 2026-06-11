using FluentValidation;
using ProjectTracker.ApplicationCore.Common.Dtos;
using ProjectTracker.ApplicationCore.Common.Mappings;
using ProjectTracker.ApplicationCore.Tasks.Requests;
using ProjectTracker.ApplicationCore.Tasks.Validator;
using ProjectTracker.Core.Entities;
using ProjectTracker.Core.Enums;
using ProjectTracker.Core.Interfaces;

namespace ProjectTracker.ApplicationCore.Tasks;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepo;
    private readonly IProjectRepository _projectRepo;
    private readonly CreateTaskValidator _createValidator;
    private readonly UpdateTaskStatusValidator _updateValidator;

    public TaskService(
        ITaskRepository taskRepo,
        IProjectRepository projectRepo,
        CreateTaskValidator createValidator,
        UpdateTaskStatusValidator updateValidator)
    {
        _taskRepo = taskRepo;
        _projectRepo = projectRepo;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<TaskItemDto> CreateAsync(CreateTaskRequest request, CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, ct);

        var taskItem = new TaskItem
        {
            TaskId = Guid.NewGuid(),
            ProjectId = request.ProjectId,
            Description = request.Description,
            Status = TaskItemStatus.Pending
        };

        await _taskRepo.CreateAsync(request.ProjectId, taskItem, ct);
        return taskItem.ToDto();
    }

    public async Task<List<TaskItemDto>> GetByProjectAsync(Guid projectId, CancellationToken ct = default)
    {
        var tasks = await _taskRepo.GetByProjectIdAsync(projectId, true, ct);
        return tasks.ToDtoList();
    }

    public async Task<TaskItemDto> UpdateStatusAsync(UpdateTaskStatusRequest request, CancellationToken ct = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, ct);

        var project = await _projectRepo.GetByIdAsync(request.ProjectId, ct);
        var taskItem = project?.Tasks.FirstOrDefault(t => t.TaskId == request.TaskId)
            ?? throw new InvalidOperationException($"Task {request.TaskId} not found in project {request.ProjectId}");

        taskItem.Status = request.Status;
        await _taskRepo.UpdateAsync(request.ProjectId, taskItem, ct);
        return taskItem.ToDto();
    }

    public async Task DeleteAsync(DeleteTaskRequest request, CancellationToken ct = default)
    {
        var project = await _projectRepo.GetByIdAsync(request.ProjectId, ct);
        var taskItem = project?.Tasks.FirstOrDefault(t => t.TaskId == request.TaskId);

        if (taskItem is not null)
            await _taskRepo.DeleteAsync(request.ProjectId, taskItem, ct);
    }
}
