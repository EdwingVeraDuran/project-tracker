using ProjectTracker.ApplicationCore.Common.Dtos;
using ProjectTracker.ApplicationCore.Projects.Requests;

namespace ProjectTracker.ApplicationCore.Projects;

public interface IProjectService
{
    Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken ct = default);
    Task<List<ProjectDto>> GetAllAsync(CancellationToken ct = default);
    Task<ProjectDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProjectDto> UpdateStatusAsync(UpdateProjectStatusRequest request, CancellationToken ct = default);
    Task DeleteAsync(DeleteProjectRequest request, CancellationToken ct = default);
}
