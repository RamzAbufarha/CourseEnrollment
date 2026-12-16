
using CourseEnrollment.ConsoleApp.Data;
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

    // Add students to repository
    foreach (Student student in data.Students)
    {
        studentRepository.Add(student);
    }

    // Add courses to repository
    foreach (Course course in data.Courses)
    {
        courseRepository.Add(course);
    }

    // Add enrollments to repository
    foreach (Enrollment enrollment in data.Enrollments)
    {
        enrollmentRepository.Add(enrollment);
    }
    
    ReportService reportService = new(
        studentRepository,
        enrollmentRepository,
        courseRepository
    );
    
    
    
    Console.WriteLine("\nStudents in COMP242:");

    Guid courseId = Guid.Parse("bbbbbbbb-2222-2222-2222-222222222222");

    foreach (Student student in reportService.GetStudentsInCourse(courseId))
    {
        Console.WriteLine($"{student.FirstName} {student.LastName}");
    }

    // Create enrollment service
    EnrollmentService enrollmentService = new(
        studentRepository,
        courseRepository,
        enrollmentRepository
    );

    ConfirmationService confirmationService = new();

    enrollmentService.StudentEnrolled += (sender, e) =>
    {
        Console.WriteLine($"Notification: Student {e.StudentId} enrolled in course {e.CourseId}.");
    };

    Console.WriteLine("Course Enrollment System");
    Console.WriteLine("------------------------");

    // Display students
    Console.WriteLine("\nStudents:");

    int studentNumber = 1;

    foreach (Student student in studentRepository.GetAll())
    {
        Console.WriteLine($"{studentNumber}. {student.FirstName} {student.LastName}");
        studentNumber++;
    }
    
    Console.WriteLine("\nStudent Count Per Course:");

    foreach (var result in reportService.GetStudentCountPerCourse())
    {
        Console.WriteLine($"{result.CourseCode}: {result.StudentCount} students");
    }
    
    Console.WriteLine("\nFull Courses:");

    foreach (Course course in reportService.GetFullCourses())
    {
        Console.WriteLine($"{course.Code} - {course.Title}");
    }
    
    Console.WriteLine("\nStudents With No Enrollments:");

    foreach (Student student in reportService.GetStudentsWithNoEnrollments())
    {
        Console.WriteLine($"{student.FirstName} {student.LastName}");
    }
    
    
    Console.WriteLine("\nAverage Grade Per Course:");

    foreach (var result in reportService.GetAverageGradePerCourse())
    {
        Console.WriteLine($"{result.CourseCode}: {result.AverageGrade:F2}");
    }
    
    Console.WriteLine("\nTop 3 Students:");

    foreach (var result in reportService.GetTopThreeStudents())
    {
        Console.WriteLine($"{result.StudentName}: {result.AverageGrade:F2}");
    }
    
    
    Console.WriteLine("\nTotal Credits Per Student:");

    foreach (var result in reportService.GetTotalCreditsPerStudent())
    {
        Console.WriteLine($"{result.StudentName}: {result.TotalCredits} credits");
    }
    
    Console.Write("\nEnter student name to search: ");
    string searchName = Console.ReadLine() ?? "";

    var searchResults = reportService.SearchStudentsByName(searchName);

    foreach (Student student in searchResults)
    {
        Console.WriteLine($"{student.FirstName} {student.LastName}");
    }
    
    Console.Write("\nEnter page number: ");
    int pageNumber = int.Parse(Console.ReadLine() ?? "1");

    Console.Write("Enter page size: ");
    int pageSize = int.Parse(Console.ReadLine() ?? "3");

    var page = reportService.GetStudentsPaged(pageNumber, pageSize);

    foreach (Student student in page)
    {
        Console.WriteLine($"{student.FirstName} {student.LastName}");
    }

    // Display courses
    Console.WriteLine("\nCourses:");

    int courseNumber = 1;

    foreach (Course course in courseRepository.GetAll())
    {
        Console.WriteLine($"{courseNumber}. {course.Code} - {course.Title}");
        courseNumber++;
    }

    // Enroll student
    
Console.WriteLine("\nEnrollment Options:");
Console.WriteLine("1. Enroll one student");
Console.WriteLine("2. Bulk enroll");

Console.Write("Choose an option: ");

if (int.TryParse(Console.ReadLine(), out int option))
{
    Console.Write("Enter Course Number: ");

    if (int.TryParse(Console.ReadLine(), out int selectedCourseNumber))
    {
        Course? course = courseRepository.GetAll()
            .ElementAtOrDefault(selectedCourseNumber - 1);

        if (course == null)
        {
            Console.WriteLine("Invalid course number.");
        }
        else if (option == 1)
        {
            Console.Write("Enter Student Number: ");

            if (int.TryParse(Console.ReadLine(), out int selectedStudentNumber))
            {
                Student? student = studentRepository.GetAll()
                    .ElementAtOrDefault(selectedStudentNumber - 1);

                if (student == null)
                {
                    Console.WriteLine("Invalid student number.");
                }
                else
                {
                    try
                    {
                        enrollmentService.Enroll(student.Id, course.Id);

                        Console.WriteLine("Enrollment successful!");

                        using CancellationTokenSource cts = new();

                        await confirmationService.SendConfirmationAsync(
                            student, course, cts.Token);
                    }
                    catch (DomainException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid student number.");
            }
        }
        else if (option == 2)
        {
            Console.Write("Enter Student Numbers separated by commas (e.g. 1,3,5): ");

            string? input = Console.ReadLine();

            if (input != null)
            {
                try
                {
                    List<Student> selectedStudents = new();

                    foreach (string number in input.Split(','))
                    {
                        if (!int.TryParse(number.Trim(), out int bulkStudentNumber))
                        {
                            throw new ArgumentException("Invalid student number.");
                        }

                        Student? student = studentRepository.GetAll()
                            .ElementAtOrDefault(bulkStudentNumber - 1);

                        if (student == null)
                        {
                            throw new ArgumentException("Student number does not exist.");
                        }

                        selectedStudents.Add(student);
                    }

                    var enrollments = selectedStudents.Select(student =>
                        (student.Id, course.Id));

                    var results = await enrollmentService.BulkEnrollAsync(enrollments);

                    using CancellationTokenSource cts = new();

                    var successfulStudents = selectedStudents
                        .Where(student => results.Any(r =>
                            r.StudentId == student.Id && r.Success))
                        .ToList();

                    foreach (var result in results.Where(r => !r.Success))
                    {
                        Console.WriteLine($"Student {result.StudentId}: {result.Error}");
                    }

                    Console.WriteLine(
                        $"Bulk enrollment completed. Successful: {successfulStudents.Count}, Failed: {results.Count - successfulStudents.Count}");

                    Task[] confirmationTasks = successfulStudents.Select(student =>
                        confirmationService.SendConfirmationAsync(
                            student, course, cts.Token)).ToArray();

                    await Task.WhenAll(confirmationTasks);
                }
                catch (DomainException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        else
        {
            Console.WriteLine("Invalid option.");
        }
    }
    else
    {
        Console.WriteLine("Invalid course number.");
    }
}
else
{
    Console.WriteLine("Invalid option.");
}


    // Update data
    data.Students = studentRepository.GetAll().ToList();
    data.Courses = courseRepository.GetAll().ToList();
    data.Enrollments = enrollmentRepository.GetAll().ToList();

    // Save data
    await dataFileService.SaveAsync(data);

    Console.WriteLine("Data saved successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}
