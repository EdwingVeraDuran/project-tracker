using FluentValidation;
using ProjectTracker.Core.Interfaces;
using ProjectTracker.ApplicationCore.Tasks.Requests;

namespace ProjectTracker.ApplicationCore.Tasks.Validator;

public class UpdateTaskStatusValidator : AbstractValidator<UpdateTaskStatusRequest>
{
    public UpdateTaskStatusValidator(IProjectRepository projectRepo)
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .MustAsync(async (id, ct) => await projectRepo.GetByIdAsync(id, ct) is not null)
            .WithMessage("Project not found");

        RuleFor(x => x.TaskId)
            .NotEmpty();

        RuleFor(x => x)
            .MustAsync(async (request, ct) =>
            {
                var project = await projectRepo.GetByIdAsync(request.ProjectId, ct);
                return project?.Tasks.Any(t => t.TaskId == request.TaskId) == true;
            })
            .WithMessage("Task not found in the specified project")
            .When(x => x.ProjectId != Guid.Empty);

        RuleFor(x => x.Status)
            .IsInEnum();
    }
}
