using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProjectTracker.Application.Projects;
using ProjectTracker.Application.Tasks;

namespace ProjectTracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITaskService, TaskService>();

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
