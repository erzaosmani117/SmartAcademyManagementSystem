using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartAcademyManagementSystem
{
    class Enrollments
    {

        //student and course are private set since enrollment shouldn't change once created
        public Student Student { get;private set; }       // Which student is enrolled
        public Courses Course { get; private set; }        // Which course the student is enrolled in
        public DateTime EnrollmentDate { get; set; } // When the enrollment happened
        public string PaymentMethod { get; set; }  // How the student paid
        public bool IsPaid { get; set; }           // Whether payment is complete
        public Dictionary<Assessments, int> Grades { get; set; } = new Dictionary<Assessments, int>();

        public Enrollments(Student student, Courses course, string paymentMethod)
        {
            Student = student;
            Course = course;
            PaymentMethod = paymentMethod;
            EnrollmentDate = DateTime.Now;
            IsPaid = true;
        }

        //Enrollments object represents the relationship between a student and a course, along with payment details.
        //These object are created when a student enrolls in a course in EnrollmentService class.
    }
}
