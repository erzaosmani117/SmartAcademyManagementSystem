using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem
{
    class Enrollments
    {
        public Student Student { get; private set; }
        public Courses Course { get; private set; }
        public DateTime EnrollmentDate { get; private set; }
        public string PaymentMethod { get; private set; }
        public bool IsPaid { get; private set; }

        // Grades per assessment
        public Dictionary<Assessments, int> Grades { get; private set; }
            = new Dictionary<Assessments, int>();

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
