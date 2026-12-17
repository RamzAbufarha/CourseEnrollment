
using CourseEnrollment.ConsoleApp.Data;
using CourseEnrollment.ConsoleApp.UI;
using CourseEnrollment.Domain.Entities;
using CourseEnrollment.Domain.Exceptions;
using CourseEnrollment.Application.Repositories;
using CourseEnrollment.Application.Services;



DataFileService dataFileService = new();

InMemoryRepository<Student> studentRepository = new();
InMemoryRepository<Course> courseRepository = new();
InMemoryRepository<Enrollment> enrollmentRepository = new();

try
{
    // Load data
    AppData data = await dataFileService.LoadAsync();

    // Add students
    foreach (Student student in data.Students)
    {
        studentRepository.Add(student);
    }

    // Add courses
    foreach (Course course in data.Courses)
    {
        courseRepository.Add(course);
    }

    // Add enrollments
    foreach (Enrollment enrollment in data.Enrollments)
    {
        enrollmentRepository.Add(enrollment);
    }

    // Create services
    EnrollmentService enrollmentService = new(
        studentRepository,
        courseRepository,
        enrollmentRepository
    );

    ConfirmationService confirmationService = new();

    ReportService reportService = new(
        studentRepository,
        enrollmentRepository,
        courseRepository
    );

    
    
    // Subscribe to enrollment event
    enrollmentService.StudentEnrolled += (sender, e) =>
    {
        Student? student = studentRepository.GetById(e.StudentId);
        Course? course =  courseRepository.GetById(e.CourseId);

        if (student != null && course != null)
        {
            Console.WriteLine($"Notification: {student.FirstName} {student.LastName} enrolled in {course.Code} - {course.Title}");
        } 
    };

    // Create and run menu
    ConsoleMenu consoleMenu = new(
        studentRepository,
        courseRepository,
        enrollmentRepository,
        enrollmentService,
        confirmationService,
        reportService
    );

    await consoleMenu.RunMainMenu();

    // Save data
    data.Students = studentRepository.GetAll().ToList();
    data.Courses = courseRepository.GetAll().ToList();
    data.Enrollments = enrollmentRepository.GetAll().ToList();

    await dataFileService.SaveAsync(data);

    Console.WriteLine("Data saved successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex}");
}
