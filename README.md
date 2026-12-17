# Course Enrollment System

## Overview

A console-based Course Enrollment System developed using C# and .NET 10. The application manages students, courses, and enrollments through a layered architecture.

It provides student and course management, individual and bulk enrollment, enrollment validation, and reporting features using LINQ.

## Project Structure

The solution is organized into three projects:

- **CourseEnrollment.Domain:** Contains domain entities, repository interfaces, and custom exceptions.
- **CourseEnrollment.Application:** Contains business logic, services, generic repositories, and enrollment operations.
- **CourseEnrollment.ConsoleApp:** Contains the console user interface, application entry point, and JSON data handling.

## Features

- List all students and courses.
- Enroll a student in a course.
- Bulk enroll multiple students asynchronously.
- Validate enrollment rules:
  - Student existence.
  - Course existence.
  - Duplicate enrollment prevention.
  - Course capacity validation.
- Handle errors using custom exceptions.
- Notify when a student is successfully enrolled.
- Simulate asynchronous enrollment confirmation.
- Load and save application data using JSON.
- Generate reports using LINQ, including:
  - Students enrolled in a course.
  - Enrollment counts per course.
  - Full courses.
  - Students with no enrollments.
  - Average grades per course.
  - Top three students by average grade.
  - Total credits per student.
  - Case-insensitive student search.
  - Student pagination.

## Technologies

- C#
- .NET 10
- LINQ
- Generics
- Interfaces and Dependency Injection
- Async/Await
- Task.WhenAll
- CancellationToken
- JSON Serialization

## How to Run

Make sure .NET 10 SDK is installed.

Run the following command from the solution directory:

```bash
dotnet run --project src/CourseEnrollment.ConsoleApp
```

## Data Storage

Application data is stored in a JSON file located in the application's Data directory.

The application loads the data when it starts and saves changes when exiting through the Save & Exit option.
