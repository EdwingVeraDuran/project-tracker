using Microsoft.EntityFrameworkCore;
using ProjectTracker.Core.Entities;
using ProjectTracker.Core.Interfaces;

namespace ProjectTracker.Infrastructure.Data.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;

    public TaskRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<TaskItem>> GetByProjectIdAsync(
        Guid projectId, bool sortedByStatus = true, CancellationToken ct = default)
    {
        var query = _db.TaskItems.Where(t => t.ProjectId == projectId);
        if (sortedByStatus)
            query = query.OrderBy(t => t.Status);
        return await query.ToListAsync(ct);
    }

    public async Task CreateAsync(Guid projectId, TaskItem taskItem, CancellationToken ct = default)
    {
        taskItem.ProjectId = projectId;
        await _db.TaskItems.AddAsync(taskItem, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Guid projectId, TaskItem taskItem, CancellationToken ct = default)
    {
        _db.TaskItems.Update(taskItem);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid projectId, TaskItem taskItem, CancellationToken ct = default)
    {
        _db.TaskItems.Remove(taskItem);
        await _db.SaveChangesAsync(ct);
    }
}
