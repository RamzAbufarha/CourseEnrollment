namespace CourseEnrollment.Domain.Exceptions;

public class StudentNotFoundException : DomainException
{
    public StudentNotFoundException(string studentName)
        : base($"Student {studentName} was not found.")
    {
    }
}