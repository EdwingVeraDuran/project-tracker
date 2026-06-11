using ProjectTracker.Application.Common.Dtos;
using ProjectTracker.Application.Tasks.Requests;

namespace ProjectTracker.Application.Tasks;

public interface ITaskService
{
    Task<TaskItemDto> CreateAsync(CreateTaskRequest request, CancellationToken ct = default);
    Task<List<TaskItemDto>> GetByProjectAsync(Guid projectId, CancellationToken ct = default);
    Task<TaskItemDto> UpdateStatusAsync(UpdateTaskStatusRequest request, CancellationToken ct = default);
    Task DeleteAsync(DeleteTaskRequest request, CancellationToken ct = default);
}