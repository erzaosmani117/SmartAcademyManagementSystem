using Npgsql;
using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem.DataAccess
{
    class AssessmentRepository
    {
        // Add new assessment to DB
        public int AddAssessment(int courseId, string title, int maxScore, string type, int weight_percentage, DateTime assessmentDate)
        {
            try
            {
                string query = @"
                    INSERT INTO Assessments
                        (course_id, title, max_score, type, weight_percentage, assessment_date)
                    VALUES 
                        (@courseId, @title, @maxScore, @type, @weight_percentage, @assessmentDate)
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
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error adding assessment: {ex.Message}");
                return -1;
            }
        }

        // Get all assessments for a specific course from DB
        public List<Assessments> GetAssessmentsByCourse(int courseId)
        {
            List<Assessments> list = new List<Assessments>();
            try
            {
                string query = @"
                    SELECT id, course_id, title, max_score, type, weight_percentage, assessment_date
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
                                int courseIdFromDb = Convert.ToInt32(reader["course_id"]);
                                string title = reader["title"].ToString();
                                int maxScore = Convert.ToInt32(reader["max_score"]);
                                string type = reader["type"].ToString();
                                int weightPercentage = Convert.ToInt32(reader["weight_percentage"]);
                                DateTime assessmentDate = Convert.ToDateTime(reader["assessment_date"]);

                                // Get course object from DB using course ID from query
                                Courses course = CourseService.GetCourseById(courseIdFromDb);

                                // Create Assessment object
                                list.Add(new Assessments(id, course, title, maxScore, weightPercentage, assessmentDate, type));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error loading assessments for course {courseId}: {ex.Message}");
            }

            return list;
        }

        // Get all assessments from DB
        public List<Assessments> GetAllAssessments()
        {
            List<Assessments> list = new List<Assessments>();
            try
            {
                string query = @"
                    SELECT id, course_id, title, max_score, type, weight_percentage, assessment_date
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
                            int courseIdFromDb = Convert.ToInt32(reader["course_id"]);
                            string title = reader["title"].ToString();
                            int maxScore = Convert.ToInt32(reader["max_score"]);
                            string type = reader["type"].ToString();
                            int weightPercentage = Convert.ToInt32(reader["weight_percentage"]);
                            DateTime assessmentDate = Convert.ToDateTime(reader["assessment_date"]);

                            Courses course = CourseService.GetCourseById(courseIdFromDb);

                            list.Add(new Assessments(id, course, title, maxScore, weightPercentage, assessmentDate, type));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error loading all assessments: {ex.Message}");
            }

            return list;
        }
    }
}
