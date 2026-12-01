using System;
using Client.Factories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly PageViewFactory? _pageViewFactory;

    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = new();

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    public MainWindowViewModel() {  }

    public MainWindowViewModel(PageViewFactory pageViewFactory)
    {
        _pageViewFactory = pageViewFactory;
        GoToHome();
    }

    [RelayCommand]
    private void GoToHome() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Home);
    [RelayCommand]
    private void GoToStudents() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Students);
    [RelayCommand]
    private void GoToAddStudents() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.AddStudent);
    [RelayCommand]
    private void GoToTeachers() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Teachers);
    [RelayCommand]
    private void GoToAddTeachers() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.AddTeacher);
    
    [RelayCommand]
    private void GoToCourses() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Courses);
    [RelayCommand]
    private void GoToAddCourses() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.AddCourse);
}


