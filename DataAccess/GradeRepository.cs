using System;
using System.Collections.Generic;
using Npgsql;

namespace SmartAcademyManagementSystem.DataAccess
{
    class GradeRepository
    {
        public void AddOrUpdateGrade(int enrollmentId, int assessmentId, int score)
        {
            var enrollment = EnrollmentService.AllEnrollments.Find(e => e.EnrollmentId == enrollmentId);
            var assessment = AssessmentService.Assessments.Find(a => a.AssessmentId == assessmentId);

            if (enrollment == null || assessment == null)
            {
                Console.WriteLine("Error: Enrollment or Assessment not found in memory.");
                return;
            }

            Grades grade = new Grades(enrollment, assessment, score);
            AddOrUpdateGrade(grade);
        }

        public void AddOrUpdateGrade(Grades grade)
        {
            try
            {
                string query = @"
                    INSERT INTO Grades (enrollment_id, assessment_id, score, graded_date)
                    VALUES (@enrollmentId, @assessmentId, @score, @gradedDate)
                    ON CONFLICT (enrollment_id, assessment_id)
                    DO UPDATE SET score = @score, graded_date = @gradedDate;";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("enrollmentId", grade.Enrollment.EnrollmentId);
                        cmd.Parameters.AddWithValue("assessmentId", grade.Assessment.AssessmentId);
                        cmd.Parameters.AddWithValue("score", grade.Score);
                        cmd.Parameters.AddWithValue("gradedDate", grade.GradedDate);

                        cmd.ExecuteNonQuery();
                    }
                }

                // Update in-memory dictionary
                grade.Enrollment.Grades[grade.Assessment] = grade.Score;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving grade: {ex.Message}");
            }
        }

        public List<Grades> GetGradesByEnrollment(int enrollmentId)
        {
            var grades = new List<Grades>();
            string query = @"
                SELECT g.id AS grade_id, g.enrollment_id, g.assessment_id, g.score, g.graded_date
                FROM Grades g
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
                            int gradeId = Convert.ToInt32(reader["grade_id"]);
                            int assessmentId = Convert.ToInt32(reader["assessment_id"]);
                            int score = Convert.ToInt32(reader["score"]);
                            DateTime gradedDate = Convert.ToDateTime(reader["graded_date"]);

                            Enrollments enrollment = EnrollmentService.AllEnrollments.Find(e => e.EnrollmentId == enrollmentId);
                            Assessments assessment = AssessmentService.Assessments.Find(a => a.AssessmentId == assessmentId);

                            if (enrollment != null && assessment != null)
                                grades.Add(new Grades(gradeId, enrollment, assessment, score, gradedDate));
                        }
                    }
                }
            }
            return grades;
        }

        public List<Grades> GetGradesByStudent(int studentId)
        {
            var grades = new List<Grades>();

            try
            {
                string query = @"
                    SELECT g.id AS grade_id, g.enrollment_id, g.assessment_id, g.score, g.graded_date
                    FROM Grades g
                    JOIN Enrollments e ON g.enrollment_id = e.id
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
                                int gradeId = Convert.ToInt32(reader["grade_id"]);
                                int enrollmentId = Convert.ToInt32(reader["enrollment_id"]);
                                int assessmentId = Convert.ToInt32(reader["assessment_id"]);
                                int score = Convert.ToInt32(reader["score"]);
                                DateTime gradedDate = Convert.ToDateTime(reader["graded_date"]);

                                Enrollments enrollment = EnrollmentService.AllEnrollments.Find(e => e.EnrollmentId == enrollmentId);
                                Assessments assessment = AssessmentService.Assessments.Find(a => a.AssessmentId == assessmentId);

                                if (enrollment != null && assessment != null)
                                    grades.Add(new Grades(gradeId, enrollment, assessment, score, gradedDate));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving grades for student {studentId}: {ex.Message}");
            }

            return grades;
        }
    }
}
