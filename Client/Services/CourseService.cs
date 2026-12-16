using System;
using Client.Interfaces;
using Client.Models;

namespace Client.Services;

public class CourseService : ICourseService
{
    public async Task Add(Course course)
    {
        var httpService = new HttpService<Course>();
        await httpService.Post("courses", course);
    }

    public async Task Delete(string id)
    {
        var httpService = new HttpService<Course>();
        await httpService.Delete("courses", id);
    }

    public async Task<CourseRestDb> Find(string courseNumber)
    {
        var httpService = new HttpService<CourseRestDb>();
        var searchCriteria = "{\"courseNumber\":" + "\"" + courseNumber + "\"}";
        return await httpService.Get("courses", searchCriteria);
    }

    public Task<List<Course>> List()
    {
        throw new NotImplementedException();
    }

    public Task Update(Course course, string _objectId)
    {
        throw new NotImplementedException();
    }
}
