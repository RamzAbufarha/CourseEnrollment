namespace CourseEnrollment.Domain.Exceptions;

public class CourseNotFoundException : DomainException
{
    
    public CourseNotFoundException(Guid courseId) 
        : base($"Course with id {courseId} was not found.") { }
    
}