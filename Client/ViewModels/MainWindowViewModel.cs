using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly PageViewFactory? _pageViewFactory;

    [ObservableProperty]
    public partial ViewModelBase currentView { get; set; } = new();

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    public MainWindowViewModel() {  }

    public MainWindowViewModel(PageViewFactory pageViewFactory)
    {
        _pageViewFactory = pageViewFactory;
        GoToHome();
    }

    [RelayCommand]
    private void GoToHome() => currentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Home);
    [RelayCommand]
    private void GoToStudents() => currentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Students);
    [RelayCommand]
    private void GoToAddStudents() => currentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.AddStudent);
    [RelayCommand]
    private void GoToTeachers() => currentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Teachers);
    [RelayCommand]
    private void GoToAddTeachers() => currentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.AddTeacher);
    
    [RelayCommand]
    private void GoToCourses() => currentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Courses);
    [RelayCommand]
    private void GoToAddCourses() => currentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.AddCourse);
}


