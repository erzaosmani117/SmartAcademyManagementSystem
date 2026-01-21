using Npgsql;
using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem.DataAccess
{
    class AssessmentRepository
    {
        public int AddAssessment(int courseId, string title, int maxScore, string type, int weight_percentage, DateTime assessmentDate)
        {
            string query = @"INSERT INTO Assessments
              (course_id, title, max_score, type, weight_percentage, assessment_date)
              VALUES (@courseId, @title, @maxScore, @type, @weight_percentage, @assessmentDate)
              RETURNING id;";

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("courseId", courseId);
                    cmd.Parameters.AddWithValue("title", title);
                    cmd.Parameters.AddWithValue("maxScore", maxScore);
                    cmd.Parameters.AddWithValue("type", type);
                    cmd.Parameters.AddWithValue("weight_percentage", weight_percentage);
                    cmd.Parameters.AddWithValue("assessmentDate", assessmentDate);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public List<Assessments> GetAssessmentsByCourse(int courseId)
        {
            List<Assessments> list = new List<Assessments>();
            string query = @"SELECT id, title, max_score, weight_percentage, assessment_date
                               FROM Assessments
                               WHERE course_id = @courseId;";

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
                            int weight = Convert.ToInt32(reader["weight_percentage"]);
                            DateTime assessmentDate = Convert.ToDateTime(reader["assessment_date"]);

                            Courses course = CourseService.GetCourseById(courseId);

                            list.Add(new Assessments(id, course, title, maxScore, weight, assessmentDate));
                        }
                    }
                }
            }

            return list;
        }

        public List<Assessments> GetAllAssessments()
        {
            List<Assessments> list = new List<Assessments>();
            string query = @"SELECT id, course_id, title, max_score, weight_percentage, assessment_date
                             FROM Assessments;";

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
                        int weight = Convert.ToInt32(reader["weight_percentage"]);
                        DateTime assessmentDate = Convert.ToDateTime(reader["assessment_date"]);

                        Courses course = CourseService.GetCourseById(courseId);

                        list.Add(new Assessments(id, course, title, maxScore, weight, assessmentDate));
                    }
                }
            }
            return list;
        }
    }
}
