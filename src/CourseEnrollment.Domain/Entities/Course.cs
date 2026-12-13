using CourseEnrollment.Domain.Interfaces;

namespace CourseEnrollment.Domain.Entities;

public class Course :IEntity
    
{
    public Guid Id { get; set; }
    public string Code { get; set; } = String.Empty;
    public string Title { get; set; } =  String.Empty;
    public int Credits { get; set; }
    public int Capacity { get; set; }
    
    
}