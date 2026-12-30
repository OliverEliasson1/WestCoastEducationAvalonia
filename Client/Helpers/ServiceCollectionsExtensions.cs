using System;
using Client.Enums;
using Client.Factories;
using Client.Interfaces;
using Client.Models;
using Client.Services;
using Client.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainWindowViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<CourseViewModel>();
        collection.AddTransient<ICourseService, CourseService>();
        collection.AddTransient<AddCourseViewModel>();

        collection.AddSingleton<Func<PageViewEnum, ViewModelBase>>(c => name => name switch
        {
            PageViewEnum.Home => c.GetRequiredService<HomeViewModel>(),
            PageViewEnum.Courses => c.GetRequiredService<CourseViewModel>(),
            PageViewEnum.AddCourse => c.GetRequiredService<AddCourseViewModel>(),
            _ => throw new InvalidOperationException()
        });
    }
}