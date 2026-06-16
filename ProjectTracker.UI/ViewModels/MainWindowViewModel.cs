using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ProjectTracker.ApplicationCore.Common.Dtos;
using ProjectTracker.UI.Navigation;

namespace ProjectTracker.UI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase, INavigator
{
    [ObservableProperty] private ViewModelBase _currentPage;

    public ObservableCollection<ProjectDto> ProjectList { get; set; }

    public MainWindowViewModel()
    {
        _currentPage = new HomeViewModel(this);
    }

    public void GoProjectDetails(ProjectDto project)
    {
        CurrentPage = new ProjectDetailViewModel(this, project);
    }

    public void GoHome()
    {
        CurrentPage = new HomeViewModel(this);
    }
}
