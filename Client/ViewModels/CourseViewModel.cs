using System;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Client.Interfaces;
using Client.Models;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class CourseViewModel : ViewModelBase
{
    private readonly ICourseService? _courseService; 
    private readonly MainWindowViewModel? _mainWindowViewModel;

    private string _courseId = string.Empty;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<Course> Courses { get; set; } = [];

    public CourseViewModel()
    {
        PageTitle = "Våra kurser";
    }

    public CourseViewModel(ICourseService courseService, MainWindowViewModel mainWindowViewModel)
    {
        _courseService = courseService;
        _mainWindowViewModel = mainWindowViewModel;
        PageTitle = "Våra kurser";

        Init();
    }

    private async void Init()
    {
        await LoadCourses();
    }

    private async Task LoadCourses()
    {
        try
        {
            Courses = new ObservableCollection<Course>(await _courseService!.List());
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);   
        }
    }
}
