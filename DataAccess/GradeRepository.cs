using Npgsql;
using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem.DataAccess
{
    class GradeRepository
    {
        /// Add or update a grade for a student in an assessment.
        public void AddOrUpdateGrade(int enrollmentId, int assessmentId, int? score)
        {
            try
            {
                string query = @"
                    INSERT INTO Grades (enrollment_id, assessment_id, score, graded_date)
                    VALUES (@enrollmentId, @assessmentId, @score, @gradedDate)
                    ON CONFLICT (enrollment_id, assessment_id) 
                    DO UPDATE SET score = EXCLUDED.score, graded_date = EXCLUDED.graded_date;";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                        cmd.Parameters.AddWithValue("assessmentId", assessmentId);
                        cmd.Parameters.AddWithValue("score", score ?? 0); // store 0 if null
                        cmd.Parameters.AddWithValue("gradedDate", DateTime.Now.Date);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving grade: {ex.Message}");
            }
        }
        /// Get all grades for a specific enrollment.
        public List<Grades> GetGradesByEnrollment(int enrollmentId)
        {
            var grades = new List<Grades>();

            try
            {
                string query = @"
                    SELECT g.id AS grade_id, g.enrollment_id, g.assessment_id, g.score, g.graded_date,
                           a.id AS assessment_id, a.title, a.max_score, a.type, a.weight_percentage, a.assessment_date, a.course_id
                    FROM Grades g
                    JOIN Assessments a ON g.assessment_id = a.id
                    WHERE g.enrollment_id = @enrollmentId;";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Build Assessment object using constructor
                                var assessment = new Assessments(
                                       Convert.ToInt32(reader["assessment_id"]),                
                                       null,                             // Course object 
                                       reader["title"].ToString(),               
                                       Convert.ToInt32(reader["max_score"]),        
                                       reader["weight_percentage"] == DBNull.Value
                                           ? 0
                                      : Convert.ToDecimal(reader["weight_percentage"]),  
                                       reader["assessment_date"] == DBNull.Value
                                       ? DateTime.Now.Date
                                     : Convert.ToDateTime(reader["assessment_date"]),  
                                      reader["type"] == DBNull.Value
                                       ? "Unknown"
                                      : reader["type"].ToString() 
                                );

                                // Build Enrollment placeholder 
                                var enrollment = new Enrollments(null, null, "LoadedFromDB")
                                {
                                    Id = enrollmentId 
                                };

                                // Build Grade object
                                var grade = new Grades(
                                    Convert.ToInt32(reader["grade_id"]), 
                                    enrollment,
                                    assessment,
                                    reader["score"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["score"]),
                                    Convert.ToDateTime(reader["graded_date"])
                                );

                                grades.Add(grade);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving grades for enrollment {enrollmentId}: {ex.Message}");
            }

            return grades;
        }
    }
}
