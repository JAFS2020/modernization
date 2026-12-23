using System;
using System.Collections.Generic;

namespace School.Legacy.Data
{
    public interface IGradebook
    {
        IList<Course> GetCourses();

        IList<StudentRow> GetStudents(int courseId);

        /// <summary>Saves all the grades or none.</summary>
        void Save(int courseId, IDictionary<int, decimal> scoresByEnrollment);
    }

    [Serializable]
    public class Course
    {
        public int Id { get; set; }

        public string Name { get; set; }
    }

    // Serializable because the grid travels to the browser and back inside the ViewState.
    [Serializable]
    public class StudentRow
    {
        public int EnrollmentId { get; set; }

        public string Student { get; set; }

        public string Email { get; set; }

        public decimal Score { get; set; }
    }
}
