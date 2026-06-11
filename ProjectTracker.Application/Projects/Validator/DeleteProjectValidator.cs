using FluentValidation;
using ProjectTracker.ApplicationCore.Projects.Requests;
using ProjectTracker.Core.Enums;
using ProjectTracker.Core.Interfaces;

namespace ProjectTracker.ApplicationCore.Projects.Validator;

public class DeleteProjectValidator : AbstractValidator<DeleteProjectRequest>
{
    public DeleteProjectValidator(IProjectRepository projectRepo)
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .MustAsync(async (id, ct) =>
            {
                var project = await projectRepo.GetByIdAsync(id, ct);
                return project is not null;
            })
            .WithMessage("Project not found")
            .MustAsync(async (id, ct) =>
            {
                var project = await projectRepo.GetByIdAsync(id, ct);
                return project is null || project.Tasks.All(t => t.Status == TaskItemStatus.Completed);
            })
            .WithMessage("Cannot delete project with active tasks. Complete or remove all tasks first.");
    }
}
