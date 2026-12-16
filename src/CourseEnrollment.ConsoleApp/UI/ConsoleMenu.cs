namespace CourseEnrollment.ConsoleApp.UI;

using CourseEnrollment.Domain.Entities;
using CourseEnrollment.Domain.Interfaces;
using CourseEnrollment.Application.Services;
using CourseEnrollment.Domain.Exceptions;

public class ConsoleMenu
{
    private readonly IRepository<Student> _studentRepository;
    private readonly IRepository<Course> _courseRepository;
    private readonly EnrollmentService _enrollmentService;
    private readonly IRepository<Enrollment> _enrollmentRepository;
    private readonly ConfirmationService _confirmationService;
    private readonly ReportService _reportService;
    
    
    public ConsoleMenu(
        IRepository<Student> studentRepository,
        IRepository<Course> courseRepository,
        IRepository<Enrollment> enrollmentRepository,
        EnrollmentService enrollmentService,
        ConfirmationService confirmationService,
        ReportService reportService)
    {
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
        _enrollmentRepository = enrollmentRepository;
        _enrollmentService = enrollmentService;
        _confirmationService = confirmationService;
        _reportService = reportService;
    }
    
    
    public void DisplayMenu()
    {
        Console.WriteLine("\nCourse Enrollment System");
        Console.WriteLine("------------------------");
        Console.WriteLine("1. List Students");
        Console.WriteLine("2. List Courses");
        Console.WriteLine("3. Enroll Student in Course");
        Console.WriteLine("4. Bulk Enroll");
        Console.WriteLine("5. Reports");
        Console.WriteLine("0. Save & Exit");
        Console.Write("Choose an option: ");
    }

    public int GetMenuChoice()
    {
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int choice))
        {
            return choice;
        }

        return -1;
    }

    public async Task RunMainMenu()
    {
        bool isRunning = true;

        while (isRunning)
        {
            DisplayMenu();
            
            int choice = GetMenuChoice();

            switch (choice)
            {
                case 1:
                    DisplayStudents();
                    break;
                case 2:
                    DisplayCourses();
                    break;
                case 3:
                    EnrollStudent();
                    break;
                case 4:
                    await BulkEnroll();
                    break;
                case 5:
                    RunReportsMenu();
                    break;
                case 0:
                    isRunning = false;
                    break;
                
                default:
                    Console.WriteLine("Invalid choice. Try again");
                    break;
            }
        }
    }

    public void DisplayStudents()
    {
        Console.WriteLine("\nStudent list");
        Console.WriteLine("---------------");

        foreach (Student student in _studentRepository.GetAll())
        {
            Console.WriteLine($"{student.FirstName} {student.LastName}");
        }
    }

    public void DisplayCourses()
    {
        Console.WriteLine("\nCourses List");
        Console.WriteLine("---------------");

        foreach (Course course in _courseRepository.GetAll())
        {
            Console.WriteLine($"{course.Code} - {course.Title}");
        }
    }

    private void EnrollStudent()
    {
        Console.WriteLine("Enter Student Number: ");
        if (!int.TryParse(Console.ReadLine(), out int studentNumber))
        {
            Console.WriteLine("Invalid student number.");
            return;
        }

        Student? student = _studentRepository.GetAll()
            .ElementAtOrDefault(studentNumber - 1);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Console.WriteLine($"\nCourses for {student.FirstName} {student.LastName}");
        Console.WriteLine("--------------------------------------");
        
        List<Course> courses = _courseRepository.GetAll().ToList();

        for (int i = 0; i < courses.Count; i++)
        {
            Course currentCourse  = courses[i];

            bool isEnrolled = _enrollmentRepository.GetAll()
                .Any(e => e.StudentId == student.Id &&
                          e.CourseId == currentCourse.Id);
            int enrolledCount = _enrollmentRepository.GetAll()
                .Count(e => e.CourseId ==  currentCourse.Id);


            string status;

            if (isEnrolled)
            {
                status = "Enrolled";
            }else if (enrolledCount >= currentCourse.Capacity)
            {
                status = "Full";
            }
            else
            {
                status = "Available";
            }
            
            Console.WriteLine($"{i + 1}. {currentCourse .Code} - {currentCourse .Title}  [{status}]");
        }
        
        Console.WriteLine("\nChoose Course Number: ");
        if (!int.TryParse(Console.ReadLine(), out int courseNumber))
        {
            Console.WriteLine("Invalid course number.");
            return;
        }
        
        Course? course = courses.ElementAtOrDefault(courseNumber - 1);
        if (course == null)
        {
            Console.WriteLine("Course not found.");
            return;
        }
        
        int selectedCourseCount  = _enrollmentRepository.GetAll()
            .Count(e => e.CourseId == course.Id);
        if (selectedCourseCount >= course.Capacity)
        {
            Console.WriteLine($"{course.Code} - {course.Title} is full. Please choose another course.");
            return;
        }
        
        try
        {
            _enrollmentService.Enroll(student.Id, course.Id);
            Console.WriteLine("Student enrolled successfully!");
        }
        catch (DuplicateEnrollmentException)
        {
            Console.WriteLine(
                $"{student.FirstName} {student.LastName}  is already enrolled in {course.Code} - {course.Title}");
        }
        catch (DomainException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }


    private async Task BulkEnroll()
    {
        Console.WriteLine("\nBulk Enrollment");
        Console.WriteLine("----------------");

        // Display courses
        Console.WriteLine("\nCourses:");

        List<Course> courses = _courseRepository.GetAll().ToList();

        for (int i = 0; i < courses.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {courses[i].Code} - {courses[i].Title}");
        }

        Console.Write("\nEnter Course Number (or 0 to cancel): ");

        string? courseInput = Console.ReadLine();

        if (courseInput?.Trim() == "0")
        {
            Console.WriteLine("Bulk enrollment cancelled.");
            return;
        }

        if (!int.TryParse(courseInput, out int courseNumber) ||
            courseNumber < 1 || courseNumber > courses.Count)
        {
            Console.WriteLine("Invalid course number.");
            return;
        }
        
        Course selectedCourse = courses[courseNumber - 1];

        // Check course capacity
        int enrolledCount = _enrollmentRepository.GetAll()
            .Count(e => e.CourseId == selectedCourse.Id);

        if (enrolledCount >= selectedCourse.Capacity)
        {
            Console.WriteLine($"{selectedCourse.Code} is full. Cannot enroll more students.");
            return;
        }
        // Display available students
        List<Student> availableStudents = _studentRepository.GetAll()
            .Where(s => !_enrollmentRepository.GetAll()
                .Any(e => e.StudentId == s.Id &&
                          e.CourseId == selectedCourse.Id))
            .ToList();
        
        if (availableStudents.Count == 0)
        {
            Console.WriteLine("No available students for this course.");
            return;
        }

        Console.WriteLine($"\nAvailable students for {selectedCourse.Code}:");
        for (int i = 0; i < availableStudents.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {availableStudents[i].FirstName} {availableStudents[i].LastName}");
        }

        // Get selected students
        Console.Write("\nEnter Student Numbers separated by commas (e.g. 1,3,5), or 0 to cancel: ");

        string? input = Console.ReadLine();

        if (input?.Trim() == "0")
        {
            Console.WriteLine("Bulk enrollment cancelled.");
            return;
        }
        
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Please enter at least one student number.");
            return;
        }

        string[] studentNumbers = input.Split(',');

        List<int> selectedNumbers = new();
        foreach (string number in studentNumbers)
        {
            if (!int.TryParse(number.Trim(), out int studentNumber) ||
                studentNumber < 1 || studentNumber > availableStudents.Count)
            {
                Console.WriteLine($"Invalid student number: {number}.");
                return;
            }
            
            if (selectedNumbers.Contains(studentNumber))
            {
                Console.WriteLine($"Student number {studentNumber} was selected more than once.");
                return;
            }

            selectedNumbers.Add(studentNumber);
        }
        
        // Prepare enrollment requests
        List<(Guid StudentId, Guid CourseId)> enrollments = new();

        foreach (int number in selectedNumbers)
        {
            Student selectedStudent = availableStudents[number - 1];

            enrollments.Add((selectedStudent.Id, selectedCourse.Id));
        }
        
        // Execute bulk enrollment
        List<(Guid StudentId, bool Success, string? Error)> results =
            await _enrollmentService.BulkEnrollAsync(enrollments);

        
        // Display results
        Console.WriteLine("\nBulk Enrollment Results");
        Console.WriteLine("-----------------------");

        foreach (var result in results)
        {
            Student student = availableStudents.First(
                s => s.Id == result.StudentId);

            if (result.Success)
            {
                Console.WriteLine(
                    $"{student.FirstName} {student.LastName}: Enrolled successfully!");

                using CancellationTokenSource cts = new();

                await _confirmationService.SendConfirmationAsync(
                    student, selectedCourse, cts.Token);
            }
            else
            {
                Console.WriteLine(
                    $"{student.FirstName} {student.LastName}: Failed - {result.Error}");
            }
        }

        
        
    }

    private void RunReportsMenu()
    {
        
        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("\nReports");
            Console.WriteLine("------------------------");
            Console.WriteLine("1. Students in a Course");
            Console.WriteLine("2. Course Enrollment Counts");
            Console.WriteLine("3. Full Courses");
            Console.WriteLine("4. Students Not Enrolled");
            Console.WriteLine("5. Average Grade Per Course");
            Console.WriteLine("6. Top 3 Students");
            Console.WriteLine("7. Total Credits Per Student");
            Console.WriteLine("8. Search Students");
            Console.WriteLine("9. Paginated Students");
            Console.WriteLine("0. Back");
            Console.Write("Choose a report: ");

            int choice = GetMenuChoice();

            if (choice == 0)
            {
                isRunning = false;
            }
            else
            {
                HandleReportChoice(choice);
            }
        }
        
        
    }

    private void HandleReportChoice(int choice)
    {
        switch (choice)
        {
            case 1:
                List<Course> courses = _courseRepository.GetAll().ToList();
                for(int i = 0; i < courses.Count; i++)
                    Console.WriteLine($"{i + 1}. {courses[i].Code} - {courses[i].Title}");
                
                Console.WriteLine("Choose course number: ");

                if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 || number > courses.Count)
                {
                    Console.WriteLine("Invalid course number.");
                    break;
                }
                var students = _reportService.GetStudentsInCourse(courses[number - 1].Id);

                foreach (var student in students)
                    Console.WriteLine($"{student.FirstName} {student.LastName}");
                break;
            
            case 2:
                foreach (var item in _reportService.GetStudentCountPerCourse())
                    Console.WriteLine($"{item.CourseCode}: {item.StudentCount} students");
                break;

            case 3:
                foreach (var course in _reportService.GetFullCourses())
                    Console.WriteLine($"{course.Code} - {course.Title}");
                break;
            
            case 4:
                foreach (var student in _reportService.GetStudentsWithNoEnrollments())
                    Console.WriteLine($"{student.FirstName} {student.LastName}");
                break;

            case 5:
                foreach (var item in _reportService.GetAverageGradePerCourse())
                    Console.WriteLine($"{item.CourseCode}: {item.AverageGrade:F2}");
                break;
            
            case 6:
                foreach (var item in _reportService.GetTopThreeStudents())
                    Console.WriteLine($"{item.StudentName}: {item.AverageGrade:F2}");
                break;

            case 7:
                foreach (var item in _reportService.GetTotalCreditsPerStudent())
                    Console.WriteLine($"{item.StudentName}: {item.TotalCredits} credits");
                break;
            
            case 8:
                Console.Write("Enter student name: ");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Name cannot be empty.");
                    break;
                }

                foreach (var student in _reportService.SearchStudentsByName(name))
                    Console.WriteLine($"{student.FirstName} {student.LastName}");
                break;
            
            case 9:
                Console.Write("Enter page number: ");

                if (!int.TryParse(Console.ReadLine(), out int page))
                {
                    Console.WriteLine("Invalid page number.");
                    break;
                }

                Console.Write("Enter page size: ");

                if (!int.TryParse(Console.ReadLine(), out int size))
                {
                    Console.WriteLine("Invalid page size.");
                    break;
                }

                try
                {
                    foreach (var student in _reportService.GetStudentsPaged(page, size))
                        Console.WriteLine($"{student.FirstName} {student.LastName}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }

                break;
            
            default:
                Console.WriteLine("Invalid report choice.");
                break;
        }
    }
}