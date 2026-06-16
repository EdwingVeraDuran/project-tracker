using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectTracker.ApplicationCore.Common.Dtos;
using ProjectTracker.UI.Navigation;

namespace ProjectTracker.UI.ViewModels;

public partial class ProjectDetailViewModel: ViewModelBase
{
    private readonly INavigator _navigator;
    [ObservableProperty] private ProjectDto _project;

    public ProjectDetailViewModel(INavigator navigator, ProjectDto project)
    {
        _navigator = navigator;
        _project = project;
    }

    [RelayCommand]
    private void GoHome() => _navigator.GoHome();
}
