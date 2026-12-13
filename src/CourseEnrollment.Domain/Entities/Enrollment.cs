using CourseEnrollment.Domain.Interfaces;

namespace CourseEnrollment.Domain.Entities;

public class Enrollment : IEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid StudentId { get; set; }

    public Guid CourseId { get; set; }

    public DateTime EnrolledAt { get; set; }

    public double? Grade { get; set; }
}