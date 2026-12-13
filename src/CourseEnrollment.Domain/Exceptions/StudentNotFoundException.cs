namespace CourseEnrollment.Domain.Exceptions;

public class StudentNotFoundException :  DomainException
{
    public StudentNotFoundException(Guid studentId) 
        : base($"Student with id {studentId} was not found.") { }
}