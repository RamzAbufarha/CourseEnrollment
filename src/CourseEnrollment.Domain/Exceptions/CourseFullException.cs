namespace CourseEnrollment.Domain.Exceptions;

public class CourseFullException : DomainException
{
    public CourseFullException(Guid courseId)
        : base($"Course with id {courseId} if full.") { }
    
}