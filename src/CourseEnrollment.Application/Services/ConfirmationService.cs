using CourseEnrollment.Domain.Entities;

namespace CourseEnrollment.Application.Services;

public class ConfirmationService
{
    public async Task SendConfirmationAsync(Student student, Course course, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Console.WriteLine($"Sending confirmation email to {student.Email}...");
        await Task.Delay(2000, cancellationToken);
        
        Console.WriteLine($"Confirmation email sent to {course.Code}.");
        
    }
    
}