using System;
using Client.Enums;
using Client.Interfaces;
using Client.Models;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExCSS;

namespace Client.ViewModels;

public partial class AddCourseViewModel : ViewModelBase
{
    private readonly ICourseService _courseService;
    [ObservableProperty]
    public partial string CourseNumber { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string CourseName { get; set; } = string.Empty;
    [ObservableProperty]
    public partial int Length{ get; set; }
    [ObservableProperty]
    public partial LengthUnitEnum LengthUnitEnum { get; set; }
    [ObservableProperty]
    public partial CourseTypeEnum CourseType { get; set; }
    [ObservableProperty]
    public partial string StartDate { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string EndDate { get; set; } = string.Empty;

    public LengthUnitEnum[] LengthUnits { get; } = Enum.GetValues<LengthUnitEnum>();
    public CourseTypeEnum[] CourseTypes { get; } = Enum.GetValues<CourseTypeEnum>();

    public AddCourseViewModel()
    {
        _courseService = new CourseService();
        PageTitle = "Ny kurs";
    }

    public AddCourseViewModel(ICourseService courseService)
    {
        _courseService = courseService;
        PageTitle = "Ny kurs";
    }

    [RelayCommand]
    private async Task Save()
    {
        Course course = new()
        {
            CourseNumber = CourseNumber,
            Title = CourseName,
            Length = Length,
            LengthUnit = LengthUnitEnum,
            CourseType = CourseType,
            StartDate = DateOnly.Parse(StartDate),
            EndDate = DateOnly.Parse(EndDate)
        };

        await _courseService.Add(course);

        ClearData();
    }
    
    private void ClearData()
    {
        CourseNumber = string.Empty;
        CourseName = string.Empty;
        Length = 0;
        LengthUnitEnum = LengthUnitEnum.Unknown;
        CourseType = CourseTypeEnum.Unknown;
        StartDate = string.Empty;
        EndDate = string.Empty;
    }
}
