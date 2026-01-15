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

        // Get all assessments for a course
        public List<Assessments> GetAssessmentsByCourse(int courseId)
        {
            List<Assessments> list = new List<Assessments>();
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
            return list;
        }

        // Get all assessments
        public List<Assessments> GetAllAssessments()
        {
            List<Assessments> list = new List<Assessments>();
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
            return list;
        }
    }
}
