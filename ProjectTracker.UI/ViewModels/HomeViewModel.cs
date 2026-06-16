using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using ProjectTracker.ApplicationCore.Common.Dtos;
using ProjectTracker.Core.Enums;
using ProjectTracker.UI.Navigation;

namespace ProjectTracker.UI.ViewModels;

public partial class HomeViewModel: ViewModelBase
{
    private readonly INavigator _navigator;
    public ObservableCollection<ProjectDto> ProjectList { get; set; }

    public HomeViewModel(INavigator navigator)
    {
        _navigator = navigator;

        ProjectList = new ObservableCollection<ProjectDto>([
            new ProjectDto(Guid.Empty, "Project Tracker", ProjectStatus.Active, 10),
            new ProjectDto(Guid.Empty, "Project Tracker", ProjectStatus.Active, 10),
            new ProjectDto(Guid.Empty, "Project Tracker", ProjectStatus.Active, 10),
            new ProjectDto(Guid.Empty, "Project Tracker", ProjectStatus.Active, 10),
            new ProjectDto(Guid.Empty, "Project Tracker", ProjectStatus.Active, 10),
            new ProjectDto(Guid.Empty, "Project Tracker", ProjectStatus.Active, 10)
        ]);
    }

    [RelayCommand]
    private void SelectProject(ProjectDto project)
    {
        _navigator.GoProjectDetails(project);
    }
}
