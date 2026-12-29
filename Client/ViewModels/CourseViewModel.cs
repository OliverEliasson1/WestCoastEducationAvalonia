using System;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Client.Interfaces;
using Client.Models;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.VisualBasic.FileIO;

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

    [RelayCommand]
    private async Task Delete(string courseNumber)
    {
        try
        {
            _courseId = courseNumber;
            _mainWindowViewModel!.IsBusy = true;
            ShowDialog = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;
        CourseRestDb course = await _courseService!.Find(_courseId);
        if (course is not null)
        {
            await _courseService!.Delete(course._id);
            await LoadCourses();
        }

        _mainWindowViewModel!.IsBusy = false;
    }
    [RelayCommand]
    private void Cancel()
    {
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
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
