using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem
{
    class Enrollments
    {
        public Student Student { get; set; }       // Which student is enrolled
        public Courses Course { get; set; }        // Which course the student is enrolled in
        public DateTime EnrollmentDate { get; set; } // When the enrollment happened
        public string PaymentMethod { get; set; }  // How the student paid
        public bool IsPaid { get; set; }           // Whether payment is complete
        public Dictionary<Assessments, int> Grades { get; set; } = new Dictionary<Assessments, int>();

        // ✅ Constructor used when student enrolls from console
        public Enrollments(Student student, Courses course, string paymentMethod)
        {
            Student = student;
            Course = course;
            PaymentMethod = paymentMethod;
            EnrollmentDate = DateTime.Now;
            IsPaid = true;
        }

        // ✅ Constructor used when loading from database
        public Enrollments(
            Student student,
            Courses course,
            DateTime enrollmentDate,
            bool isPaid,
            string paymentMethod = "LoadedFromDB")
        {
            Student = student;
            Course = course;
            EnrollmentDate = enrollmentDate;
            IsPaid = isPaid;
            PaymentMethod = paymentMethod;
        }
    }
}
