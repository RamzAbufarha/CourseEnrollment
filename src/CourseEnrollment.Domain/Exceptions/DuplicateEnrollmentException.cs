namespace CourseEnrollment.Domain.Exceptions;

public class DuplicateEnrollmentException : DomainException
{
    public DuplicateEnrollmentException(Guid studentId, Guid courseId)
        : base($"Student {studentId} is already enrolled in course {courseId}.")
    {
    }
}