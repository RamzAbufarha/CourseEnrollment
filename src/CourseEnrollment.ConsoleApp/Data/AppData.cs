using CourseEnrollment.Domain.Entities;

namespace CourseEnrollment.ConsoleApp.Data;

public class AppData
{
    public List<Student> Students { get; set; } = new();
    public List<Course> Courses { get; set; } = new();
    public List<Enrollment> Enrollments { get; set; } = new();
}