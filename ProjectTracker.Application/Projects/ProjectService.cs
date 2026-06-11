using FluentValidation;
using ProjectTracker.ApplicationCore.Common.Dtos;
using ProjectTracker.ApplicationCore.Common.Mappings;
using ProjectTracker.ApplicationCore.Projects.Requests;
using ProjectTracker.ApplicationCore.Projects.Validator;
using ProjectTracker.Core.Entities;
using ProjectTracker.Core.Enums;
using ProjectTracker.Core.Interfaces;

namespace ProjectTracker.ApplicationCore.Projects;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _repo;
    private readonly CreateProjectValidator _createValidator;
    private readonly UpdateProjectStatusValidator _updateValidator;
    private readonly DeleteProjectValidator _deleteValidator;

    public ProjectService(
        IProjectRepository repo,
        CreateProjectValidator createValidator,
        UpdateProjectStatusValidator updateValidator,
        DeleteProjectValidator deleteValidator)
    {
        _repo = repo;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _deleteValidator = deleteValidator;
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, ct);

        var project = new Project
        {
            ProjectId = Guid.NewGuid(),
            Name = request.Name,
            Status = ProjectStatus.Planning,
            Tasks = []
        };

        await _repo.AddAsync(project, ct);
        return project.ToDto();
    }

    public async Task<List<ProjectDto>> GetAllAsync(CancellationToken ct = default)
    {
        var projects = await _repo.GetAllAsync(ct);
        return projects.ToDtoList();
    }

    public async Task<ProjectDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var project = await _repo.GetByIdAsync(id, ct);
        return project?.ToDto();
    }

    public async Task<ProjectDto> UpdateStatusAsync(UpdateProjectStatusRequest request, CancellationToken ct = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, ct);

        var project = await _repo.GetByIdAsync(request.ProjectId, ct)
            ?? throw new InvalidOperationException($"Project {request.ProjectId} not found");

        project.Status = request.Status;
        await _repo.UpdateAsync(project, ct);
        return project.ToDto();
    }

    public async Task DeleteAsync(DeleteProjectRequest request, CancellationToken ct = default)
    {
        await _deleteValidator.ValidateAndThrowAsync(request, ct);
        await _repo.DeleteAsync(request.ProjectId, ct);
    }
}
