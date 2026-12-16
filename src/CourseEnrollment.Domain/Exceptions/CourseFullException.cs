namespace CourseEnrollment.Domain.Exceptions;

public class CourseFullException : DomainException
{
    public CourseFullException(string courseCode)
        : base($"Course {courseCode} is full.")
    {
    }
}