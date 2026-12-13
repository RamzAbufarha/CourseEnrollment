using CourseEnrollment.Domain.Interfaces;

namespace CourseEnrollment.Domain.Entities;

public class Student : IEntity
{

    public Guid Id  { get; set; } 
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } =  string.Empty;
    public DateTime DateOfBirth  { get; set; }

}