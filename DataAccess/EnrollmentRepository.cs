using Npgsql;
using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem.DataAccess
{
    class EnrollmentRepository
    {
        // Add a new enrollment
        public void AddEnrollment(int studentId, int courseId)
        {
            try
            {
                string query = @"INSERT INTO Enrollments
                                 (student_id, course_id, enrollment_date)
                                 VALUES (@studentId, @courseId, @enrollmentDate)
                                 ON CONFLICT (student_id, course_id) DO NOTHING;";

                using (NpgsqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("studentId", studentId);
                        cmd.Parameters.AddWithValue("courseId", courseId);
                        cmd.Parameters.AddWithValue("enrollmentDate", DateTime.Now.Date);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding enrollment for student {studentId} in course {courseId}: {ex.Message}");
            }
        }

        public List<int> GetCourseIdsByStudent(int studentId)
        {
            List<int> courseIds = new List<int>();

            string query = @"SELECT course_id FROM Enrollments WHERE student_id = @studentId";

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("studentId", studentId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            courseIds.Add(Convert.ToInt32(reader["course_id"]));
                        }
                    }
                }
            }

            return courseIds;
        }


        // Get all students enrolled in a course
        public Dictionary<int, (int studentId, string firstName, string lastName)> GetEnrollmentsByCourse(int courseId)
        {
            var result = new Dictionary<int, (int, string, string)>();

            try
            {
                string query = @"
                    SELECT e.id AS enrollment_id, u.id AS student_id, u.first_name, u.last_name
                    FROM Enrollments e
                    JOIN Students s ON e.student_id = s.id
                    JOIN Users u ON s.id = u.id
                    WHERE e.course_id = @courseId";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("courseId", courseId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int enrollmentId = Convert.ToInt32(reader["enrollment_id"]);
                                int studentId = Convert.ToInt32(reader["student_id"]);
                                string firstName = reader["first_name"].ToString();
                                string lastName = reader["last_name"].ToString();

                                result[enrollmentId] = (studentId, firstName, lastName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving enrollments for course {courseId}: {ex.Message}");
            }

            return result;
        }
    }
}
