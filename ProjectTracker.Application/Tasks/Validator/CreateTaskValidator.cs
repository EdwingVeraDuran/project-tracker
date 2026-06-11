using FluentValidation;
using ProjectTracker.Core.Interfaces;
using ProjectTracker.ApplicationCore.Tasks.Requests;

namespace ProjectTracker.ApplicationCore.Tasks.Validator;

public class CreateTaskValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskValidator(IProjectRepository projectRepo)
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .MustAsync(async (id, ct) => await projectRepo.GetByIdAsync(id, ct) is not null)
            .WithMessage("Project not found");

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(500);
    }
}
