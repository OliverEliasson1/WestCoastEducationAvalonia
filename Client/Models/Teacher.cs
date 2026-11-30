namespace Client.Models;

public class Teacher : Person
{
    public List<string> KnowledgeAreas { get; set; } = [];
    public List<string> CourseNumbers {get; set;} = [];
}
