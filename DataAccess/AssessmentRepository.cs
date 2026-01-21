using Npgsql;
using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem.DataAccess
{
    class AssessmentRepository
    {
        // Add new assessment (without dueDate in DB)
        public int AddAssessment(int courseId, string title, int maxScore)
        {
            try
            {
                string query = @"INSERT INTO Assessments
                                 (course_id, title, max_score)
                                 VALUES (@courseId, @title, @maxScore)
                                 RETURNING id;";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("courseId", courseId);
                        cmd.Parameters.AddWithValue("title", title);
                        cmd.Parameters.AddWithValue("maxScore", maxScore);

                        int newId = Convert.ToInt32(cmd.ExecuteScalar());
                        return newId;
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine($"Database error while adding assessment: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Data format error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }

            return -1; // Return -1 if insertion failed
        }

        // Get all assessments for a course
        public List<Assessments> GetAssessmentsByCourse(int courseId)
        {
            List<Assessments> list = new List<Assessments>();

            try
            {
                string query = @"SELECT id, title, max_score FROM Assessments WHERE course_id = @courseId";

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
                                int id = Convert.ToInt32(reader["id"]);
                                string title = reader["title"].ToString();
                                int maxScore = Convert.ToInt32(reader["max_score"]);

                                Courses course = CourseService.GetCourseById(courseId);

                                list.Add(new Assessments(id, course, title, maxScore));
                            }
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine($"Database error while fetching assessments: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }

            return list;
        }

        // Get all assessments
        public List<Assessments> GetAllAssessments()
        {
            List<Assessments> list = new List<Assessments>();

            try
            {
                string query = @"SELECT id, course_id, title, max_score FROM Assessments";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = Convert.ToInt32(reader["id"]);
                            int courseId = Convert.ToInt32(reader["course_id"]);
                            string title = reader["title"].ToString();
                            int maxScore = Convert.ToInt32(reader["max_score"]);

                            Courses course = CourseService.GetCourseById(courseId);

                            list.Add(new Assessments(id, course, title, maxScore));
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine($"Database error while fetching all assessments: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }

            return list;
        }
    }
}
