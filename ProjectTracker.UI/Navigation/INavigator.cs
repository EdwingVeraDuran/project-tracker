using ProjectTracker.ApplicationCore.Common.Dtos;

namespace ProjectTracker.UI.Navigation;

public interface INavigator
{
    void GoProjectDetails(ProjectDto project);
    void GoHome();
}
