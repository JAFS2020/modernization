using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace School.Legacy.Data
{
    /// <summary>ADO.NET as it was written then: readers, commands and one transaction by hand.</summary>
    public class SqlGradebook : IGradebook
    {
        private readonly string _connectionString;

        public SqlGradebook(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IList<Course> GetCourses()
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SELECT TOP (50) Id, Name FROM dbo.Courses ORDER BY Id;", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    var courses = new List<Course>();
                    while (reader.Read())
                    {
                        courses.Add(new Course { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                    }

                    return courses;
                }
            }
        }

        public IList<StudentRow> GetStudents(int courseId)
        {
            const string Query = @"
SELECT e.Id, s.Name, s.Email, e.Score
FROM dbo.Enrollments AS e
JOIN dbo.Students AS s ON s.Id = e.StudentId
WHERE e.CourseId = @CourseId
ORDER BY s.Name, e.Id;";
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(Query, connection))
            {
                command.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    var rows = new List<StudentRow>();
                    while (reader.Read())
                    {
                        rows.Add(new StudentRow
                        {
                            EnrollmentId = reader.GetInt32(0),
                            Student = reader.GetString(1),
                            Email = reader.GetString(2),
                            Score = reader.GetDecimal(3),
                        });
                    }

                    return rows;
                }
            }
        }

        public void Save(int courseId, IDictionary<int, decimal> scoresByEnrollment)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                using (var command = new SqlCommand(
                    "UPDATE dbo.Enrollments SET Score = @Score WHERE Id = @Id AND CourseId = @CourseId;",
                    connection,
                    transaction))
                {
                    command.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                    var id = command.Parameters.Add("@Id", SqlDbType.Int);
                    var score = command.Parameters.Add("@Score", SqlDbType.Decimal);
                    score.Precision = 4;
                    score.Scale = 1;
                    foreach (var pair in scoresByEnrollment)
                    {
                        id.Value = pair.Key;
                        score.Value = pair.Value;
                        if (command.ExecuteNonQuery() != 1)
                        {
                            // Leaving without Commit undoes every change.
                            throw new InvalidOperationException("A student is not in this course.");
                        }
                    }

                    transaction.Commit();
                }
            }
        }
    }
}
