using FluentValidation;
using ProjectTracker.Core.Interfaces;
using ProjectTracker.Application.Tasks.Requests;

namespace ProjectTracker.Application.Tasks.Validator;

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
