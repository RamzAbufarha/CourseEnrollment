namespace CourseEnrollment.Domain.Exceptions;

public class DuplicateEnrollmentException : DomainException
{
    public DuplicateEnrollmentException(string studentName, string courseCode)
        : base($"{studentName} is already enrolled in {courseCode}.")
    {
    }
}