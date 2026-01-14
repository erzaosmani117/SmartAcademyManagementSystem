using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem
{
    class Student : Users
    {
        public string Address { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public List<string> EnrolledCourses { get; set; } = new List<string>();

        public Student(
            int userId,
            string firstName,
            string lastName,
            string email,
            string password,
            string address,
            DateTime birthDate,
            DateTime enrollmentDate
        ) : base(userId, firstName, lastName, email, password, "student")
        {
            Address = address;
            BirthDate = birthDate;
            EnrollmentDate = enrollmentDate;
        }

        public bool EnrollCourse(string course)
        {
            if (!EnrolledCourses.Contains(course))
            {
                EnrolledCourses.Add(course);
                Console.WriteLine($"Successfully enrolled in {course}");
                return true;
            }
            Console.WriteLine($"Already enrolled in {course}");
            return false;
        }

        public void ViewGrades()
        {
            Console.WriteLine("Grades feature coming soon...");
        }

        public override void ShowMenu()
        {
            Console.WriteLine("===== STUDENT MENU =====");
            Console.WriteLine("1. Enroll Course");
            Console.WriteLine("2. View Grades");
            Console.WriteLine("3. Logout");
        }
    }
}
