namespace CourseEnrollment.Application.Events;

public class StudentEnrolledEventArgs : EventArgs
{
    public Guid StudentId { get;}
    public Guid CourseId { get;}

    public StudentEnrolledEventArgs(Guid studentId, Guid courseId)
    {
        StudentId = studentId;
        CourseId = courseId;
    }
    
}