using SmartAcademyManagementSystem;
using System;

namespace SmartAcademyManagementSystem
{
    class Grades
    {
        public int Id { get; set; }  // matches the database column 'id'
        public Enrollments Enrollment { get; set; }
        public Assessments Assessment { get; set; }
        public int? Score { get; set; }  // nullable
        public DateTime GradedDate { get; set; }

        // Constructor for loading from DB
        public Grades(int id, Enrollments enrollment, Assessments assessment, int? score, DateTime gradedDate)
        {
            Id = id;
            Enrollment = enrollment;
            Assessment = assessment;
            Score = score;
            GradedDate = gradedDate;
        }

        // Constructor for creating new grade
        public Grades(Enrollments enrollment, Assessments assessment, int? score)
        {
            Enrollment = enrollment;
            Assessment = assessment;
            Score = score;
            GradedDate = DateTime.Now.Date;
        }

        public void ShowDetails()
        {
            Console.WriteLine($"Assessment: {Assessment.Title} | Student: {Enrollment.Student.FirstName} {Enrollment.Student.LastName} | Score: {Score} | Date: {GradedDate:yyyy-MM-dd}");
        }
    }
}
