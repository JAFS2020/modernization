using Microsoft.EntityFrameworkCore;

namespace School.Api.Data;

/// <summary>Maps the tables of the old system. Both systems share them while the change lasts.</summary>
public sealed class SchoolContext(DbContextOptions<SchoolContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Student> Students => Set<Student>();

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    public DbSet<Mark> Marks => Set<Mark>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(course =>
        {
            course.Property(c => c.Code).HasMaxLength(10).IsUnicode(false);
            course.Property(c => c.Name).HasMaxLength(100);
            course.Property(c => c.Term).HasColumnType("char(6)");
            course.HasIndex(c => c.Term);
        });
        modelBuilder.Entity<Student>(student =>
        {
            student.Property(s => s.Name).HasMaxLength(100);
            student.Property(s => s.Email).HasMaxLength(200).IsUnicode(false);
        });
        modelBuilder.Entity<Enrollment>(enrollment =>
        {
            enrollment.Property(e => e.Score).HasPrecision(4, 1);
            enrollment.Property(e => e.Version).IsRowVersion();
            enrollment.HasOne(e => e.Course).WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Restrict);
            enrollment.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Restrict);
            enrollment.HasIndex(e => new { e.CourseId, e.StudentId }).IsUnique().IncludeProperties(e => e.Score);
        });
        modelBuilder.Entity<Mark>(mark =>
        {
            mark.HasKey(m => new { m.EnrollmentId, m.Assessment });
            mark.Property(m => m.Score).HasPrecision(4, 1);
            mark.HasOne<Enrollment>().WithMany().HasForeignKey(m => m.EnrollmentId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}

public sealed class Course
{
    public int Id { get; init; }

    public required string Code { get; init; }

    public required string Name { get; init; }

    /// <summary>Year and half, such as 2026-1.</summary>
    public required string Term { get; init; }
}

public sealed class Student
{
    public int Id { get; init; }

    public required string Name { get; init; }

    public required string Email { get; init; }
}

public sealed class Enrollment
{
    public int Id { get; init; }

    public int CourseId { get; init; }

    public Course? Course { get; init; }

    public int StudentId { get; init; }

    public Student? Student { get; init; }

    public decimal Score { get; set; }

    /// <summary>SQL Server changes it on every update. It reveals that someone else saved first.</summary>
    public byte[] Version { get; init; } = [];
}

/// <summary>One of the five partial marks of a student in a course.</summary>
public sealed class Mark
{
    public int EnrollmentId { get; init; }

    public byte Assessment { get; init; }

    public decimal Score { get; init; }
}
