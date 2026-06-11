using FluentValidation;
using ProjectTracker.ApplicationCore.Projects.Requests;
using ProjectTracker.Core.Interfaces;

namespace ProjectTracker.ApplicationCore.Projects.Validator;

public class CreateProjectValidator : AbstractValidator<CreateProjectRequest>
{
    public CreateProjectValidator(IProjectRepository projectRepo)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200)
            .MustAsync(async (name, ct) => !await projectRepo.ExistsAsync(name, ct))
            .WithMessage("A project with this name already exists");
    }
}
