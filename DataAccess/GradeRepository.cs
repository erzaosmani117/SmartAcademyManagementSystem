using Npgsql;
using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem.DataAccess
{
    class GradeRepository
    {
        // Add or update a grade
        public void AddOrUpdateGrade(int enrollmentId, int assessmentId, int score)
        {
            try
            {
                string query = @"INSERT INTO Grades (enrollment_id, assessment_id, score)
                                 VALUES (@enrollmentId, @assessmentId, @score)
                                 ON CONFLICT (enrollment_id, assessment_id)
                                 DO UPDATE SET score = @score;";

                using (NpgsqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                        cmd.Parameters.AddWithValue("assessmentId", assessmentId);
                        cmd.Parameters.AddWithValue("score", score);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (NpgsqlException dbEx)
            {
                Console.WriteLine($"Database error while adding/updating grade: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while adding/updating grade: {ex.Message}");
            }
        }

        // Get all students enrolled in a course with their enrollment IDs
        public Dictionary<int, (int studentId, string firstName, string lastName)> GetEnrollmentsByCourse(int courseId)
        {
            var dict = new Dictionary<int, (int, string, string)>();

            try
            {
                string query = @"SELECT e.id as enrollment_id, s.id as student_id, s.first_name, s.last_name
                                 FROM Enrollments e
                                 JOIN Students st ON e.student_id = st.id
                                 JOIN Users s ON st.id = s.id
                                 WHERE e.course_id = @courseId;";

                using (NpgsqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("courseId", courseId);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int enrollmentId = Convert.ToInt32(reader["enrollment_id"]);
                                int studentId = Convert.ToInt32(reader["student_id"]);
                                string firstName = reader["first_name"].ToString();
                                string lastName = reader["last_name"].ToString();

                                dict[enrollmentId] = (studentId, firstName, lastName);
                            }
                        }
                    }
                }
            }
            catch (NpgsqlException dbEx)
            {
                Console.WriteLine($"Database error while retrieving enrollments: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while retrieving enrollments: {ex.Message}");
            }

            return dict;
        }
    }
}
