using System;
using System.Collections.Generic;
using System.Linq;

namespace School.Legacy.Data
{
    /// <summary>The same 3 courses and 90 students every time. It lets the pages run without a database.</summary>
    public class SampleGradebook : IGradebook
    {
        private const int StudentsByCourse = 30;

        private static readonly string[] Names =
        {
            "Ada", "Bruno", "Carla", "Diego", "Elena", "Fabio", "Gina", "Hugo", "Irene", "Javier",
        };

        private static readonly string[] Surnames = { "Rivas", "Soto", "Vega" };

        private static readonly Dictionary<int, decimal> Scores =
            Enumerable.Range(1, 3 * StudentsByCourse).ToDictionary(id => id, id => 8m + (id * 7 % 13));

        private static readonly object Turn = new object();

        public IList<Course> GetCourses()
        {
            return new[] { "Algebra", "Biology", "History" }
                .Select((name, index) => new Course { Id = index + 1, Name = name })
                .ToList();
        }

        public IList<StudentRow> GetStudents(int courseId)
        {
            lock (Turn)
            {
                return Enumerable.Range(0, StudentsByCourse).Select(index =>
                {
                    var id = ((courseId - 1) * StudentsByCourse) + index + 1;
                    var name = Names[index % Names.Length] + " " + Surnames[index / Names.Length];
                    return new StudentRow
                    {
                        EnrollmentId = id,
                        Student = name,
                        Email = name.ToLowerInvariant().Replace(' ', '.') + "@school.example",
                        Score = Scores[id],
                    };
                }).ToList();
            }
        }

        public void Save(int courseId, IDictionary<int, decimal> scoresByEnrollment)
        {
            lock (Turn)
            {
                var first = ((courseId - 1) * StudentsByCourse) + 1;
                if (scoresByEnrollment.Keys.Any(id => id < first || id >= first + StudentsByCourse))
                {
                    throw new InvalidOperationException("A student is not in this course.");
                }

                foreach (var pair in scoresByEnrollment)
                {
                    Scores[pair.Key] = pair.Value;
                }
            }
        }
    }
}
