using FluentValidation;
using ProjectTracker.ApplicationCore.Projects.Requests;
using ProjectTracker.Core.Interfaces;

namespace ProjectTracker.ApplicationCore.Projects.Validator;

public class UpdateProjectStatusValidator : AbstractValidator<UpdateProjectStatusRequest>
{
    public UpdateProjectStatusValidator(IProjectRepository projectRepo)
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .MustAsync(async (id, ct) => await projectRepo.GetByIdAsync(id, ct) is not null)
            .WithMessage("Project not found");

        RuleFor(x => x.Status)
            .IsInEnum();
    }
}
