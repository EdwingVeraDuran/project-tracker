using ProjectTracker.Core.Entities;

namespace ProjectTracker.Core.Interfaces;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetByProjectIdAsync(Guid projectId, bool sortedByStatus = true, CancellationToken ct = default);
    Task UpdateAsync(Guid projectId, TaskItem taskItem, CancellationToken ct = default);
    Task CreateAsync(Guid projectId, TaskItem taskItem, CancellationToken ct = default);
    Task DeleteAsync(Guid projectId, TaskItem taskItem, CancellationToken ct = default);
}