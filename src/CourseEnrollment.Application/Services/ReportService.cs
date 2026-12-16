using CourseEnrollment.Domain.Entities;
using CourseEnrollment.Domain.Interfaces;

namespace CourseEnrollment.Application.Services;

public class ReportService
{
    private readonly IRepository<Student> _studentRepository;
    private readonly IRepository<Enrollment> _enrollmentRepository;
    private readonly IRepository<Course> _courseRepository;

    public ReportService(
        IRepository<Student> studentRepository,
        IRepository<Enrollment> enrollmentRepository,
        IRepository<Course> courseRepository)
    {
        _studentRepository = studentRepository;
        _enrollmentRepository = enrollmentRepository;
        _courseRepository = courseRepository;
    }

    public IEnumerable<Student> GetStudentsInCourse(Guid courseId)
    {
        var studentIds = _enrollmentRepository.Find(
            e => e.CourseId == courseId
        ).Select(e => e.StudentId);

        return _studentRepository.Find(
            s => studentIds.Contains(s.Id)
        ).OrderBy(s => s.LastName);
    }
    
    public IEnumerable<(string CourseCode, int StudentCount)>
        GetStudentCountPerCourse()
    {
        var enrollmentGroups = _enrollmentRepository.GetAll()
            .GroupBy(e => e.CourseId)
            .ToDictionary(group => group.Key, group => group.Count());

        return _courseRepository.GetAll()
            .Select(course => (
                CourseCode: course.Code,
                StudentCount: enrollmentGroups.GetValueOrDefault(course.Id, 0)
            ));
    }
    
    public IEnumerable<Course> GetFullCourses()
    {
        return _courseRepository.GetAll()
            .Where(course => _enrollmentRepository.Find(e => e.CourseId == course.Id).Count() >= course.Capacity);
    }
    
    public IEnumerable<Student> GetStudentsWithNoEnrollments()
    {
        var students = from student in _studentRepository.GetAll()
            where !_enrollmentRepository.GetAll().Any(enrollment => enrollment.StudentId == student.Id)
            select student;

        return students;
    }

    public IEnumerable<(string CourseCode, double AverageGrade)> GetAverageGradePerCourse()
    {
        return _courseRepository.GetAll().Select(course =>
        {
            var grades = _enrollmentRepository.Find(e => e.CourseId == course.Id && e.Grade.HasValue)
                .Select(e => e.Grade.GetValueOrDefault());
            
            return (
                CourseCode: course.Code,
                AverageGrade: grades.Any() ? grades.Average() : 0);
        });
    }

    public IEnumerable<(string StudentName, double AverageGrade)>
        GetTopThreeStudents()
    {
        return _studentRepository.GetAll()
            .Select(student =>
            {
                var grades = _enrollmentRepository.Find(
                    e => e.StudentId == student.Id && e.Grade.HasValue
                ).Select(e => e.Grade.GetValueOrDefault()).ToList();

                return (
                    StudentName: $"{student.FirstName} {student.LastName}",
                    AverageGrade: grades.Count > 0
                        ? grades.Average()
                        : (double?)null
                );
            })
            .Where(student => student.AverageGrade.HasValue)
            .OrderByDescending(student => student.AverageGrade)
            .Take(3)
            .Select(student => (
                student.StudentName,
                student.AverageGrade!.Value
            ));
    }
    
    public IEnumerable<(string StudentName, int TotalCredits)> GetTotalCreditsPerStudent()
    {
        return from student in _studentRepository.GetAll()
            join enrollment in _enrollmentRepository.GetAll()
                on student.Id equals enrollment.StudentId
            join course in _courseRepository.GetAll()
                on enrollment.CourseId equals course.Id
                group course by student into studentCourses
                select (
                    StudentName: $"{studentCourses.Key.FirstName} {studentCourses.Key.LastName}", 
                    TotalCredits: studentCourses.Sum(course => course.Credits));
    }

    public IEnumerable<Student> SearchStudentsByName(string name)
    {
        return _studentRepository.Find(student => $"{student.FirstName} {student.LastName}".Contains(name, StringComparison.OrdinalIgnoreCase));
    }


    public IEnumerable<Student> GetStudentsPaged(int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentException("Page number must be greater than 0.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentException("Page size must be greater than 0");
        }

        return _studentRepository.GetAll()
            .OrderBy(student => student.LastName).Skip((pageNumber - 1) * pageSize).Take(pageSize);
    }
}