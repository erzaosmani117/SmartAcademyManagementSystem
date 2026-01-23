using Npgsql;
using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem.DataAccess
{
    class EnrollmentRepository
    {
        /// Add a new enrollment and return its id.
        public int AddEnrollmentAndGetId(int studentId, int courseId)
        {
            int enrollmentId = 0;

            try
            {
                string query = @"
                    INSERT INTO Enrollments (student_id, course_id, enrollment_date)
                    VALUES (@studentId, @courseId, @enrollmentDate)
                    ON CONFLICT (student_id, course_id) DO NOTHING
                    RETURNING id;";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("studentId", studentId);
                        cmd.Parameters.AddWithValue("courseId", courseId);
                        cmd.Parameters.AddWithValue("enrollmentDate", DateTime.Now.Date);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            enrollmentId = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding enrollment for student {studentId} in course {courseId}: {ex.Message}");
            }

            return enrollmentId;
        }
        /// Get all enrollments for a student (id → course_id)

        public Dictionary<int, int> GetEnrollmentsByStudent(int studentId)
        {
            var enrollments = new Dictionary<int, int>();

            try
            {
                string query = @"
                    SELECT e.id, e.course_id
                    FROM Enrollments e
                    WHERE e.student_id = @studentId;"; 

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
                                int enrollmentId = Convert.ToInt32(reader["id"]); 
                                int courseId = Convert.ToInt32(reader["course_id"]);
                                enrollments[enrollmentId] = courseId;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving enrollments for student {studentId}: {ex.Message}");
            }

            return enrollments;
        }
        /// Get all students enrolled in a course (id - student info)
        /// Get all students enrolled in a course (enrollment_id - student info)
        public Dictionary<int, (int studentId, string firstName, string lastName)> GetEnrollmentsByCourse(int courseId)
        {
            var result = new Dictionary<int, (int, string, string)>();

            try
            {
                string query = @"
            SELECT  e.id AS enrollment_id, s.id AS student_id, u.first_name, u.last_name
            FROM Enrollments e
            JOIN Students s ON e.student_id = s.id
            JOIN Users u ON s.id = u.id
            WHERE e.course_id = @courseId;";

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
