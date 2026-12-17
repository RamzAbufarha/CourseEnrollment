using CourseEnrollment.Domain.Entities;
using CourseEnrollment.Domain.Exceptions;
using CourseEnrollment.Domain.Interfaces;

using CourseEnrollment.Application.Events;

namespace CourseEnrollment.Application.Services;

public class EnrollmentService
{
    private readonly IRepository<Student> _studentRepository;
    private readonly IRepository<Course> _courseRepository;
    private readonly IRepository<Enrollment> _enrollmentRepository;
    
    public event EventHandler<StudentEnrolledEventArgs>? StudentEnrolled;
    
    
    private readonly SemaphoreSlim _bulkEnrollmentLock = new(1, 1);
    
    public EnrollmentService(
        IRepository<Student> studentRepository,
        IRepository<Course> courseRepository,
        IRepository<Enrollment> enrollmentRepository)
    {
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
        _enrollmentRepository = enrollmentRepository;
    }

    public void Enroll(Guid studentId, Guid courseId)
    {
        Student? student = _studentRepository.GetById(studentId);

        if (student == null)
        {
            throw new StudentNotFoundException("Selected student");
        }
        
        Course?  course = _courseRepository.GetById(courseId);

        if (course == null)
        {
            throw new CourseNotFoundException(courseId);
        }
        
        bool alreadyEnrolled = _enrollmentRepository.Find(
            e => e.StudentId == studentId && e.CourseId == courseId).Any();
        
        if (alreadyEnrolled)
        {
            string studentName = $"{student.FirstName} {student.LastName}";

            throw new DuplicateEnrollmentException(studentName, course.Code);
        }

        int enrolledCount = _enrollmentRepository.Find(e => e.CourseId == courseId).Count();

       
        if (enrolledCount >= course.Capacity)
        {
            throw new CourseFullException(course.Code);
            
        }

        Enrollment enrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrolledAt = DateTime.Now
        };
        
        _enrollmentRepository.Add(enrollment);
        
        StudentEnrolled?.Invoke(
            this, 
            new StudentEnrolledEventArgs(studentId, courseId)
            );
    }


    public async Task<List<(Guid StudentId, bool Success, string? Error)>>
        BulkEnrollAsync(IEnumerable<(Guid StudentId, Guid CourseId)> enrollments)
    {
        Task<(Guid StudentId, bool Success, string? Error)>[] tasks = enrollments.Select(async item =>
        {
            await _bulkEnrollmentLock.WaitAsync();

            try
            {
                Enroll(item.StudentId, item.CourseId);

                return (item.StudentId, true, (string?)null);
            }
            catch (DomainException ex)
            {
                return (item.StudentId, false, ex.Message);
            }
            finally
            {
                _bulkEnrollmentLock.Release();
            }
        }).ToArray();

        return (await Task.WhenAll(tasks)).ToList();
    }


    
}