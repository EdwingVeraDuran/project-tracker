using ProjectTracker.ApplicationCore.Common.Dtos;
using ProjectTracker.ApplicationCore.Tasks.Requests;

namespace ProjectTracker.ApplicationCore.Tasks;

public interface ITaskService
{
    Task<TaskItemDto> CreateAsync(CreateTaskRequest request, CancellationToken ct = default);
    Task<List<TaskItemDto>> GetByProjectAsync(Guid projectId, CancellationToken ct = default);
    Task<TaskItemDto> UpdateStatusAsync(UpdateTaskStatusRequest request, CancellationToken ct = default);
    Task DeleteAsync(DeleteTaskRequest request, CancellationToken ct = default);
}