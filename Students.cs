using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem
{
    class Student : Users
    {
        public string Address { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public List<string> EnrolledCourses { get; private set; } = new List<string>();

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

        // Change the EnrollCourse method to accept a Courses object and extract its Title property
        public bool EnrollCourse(Courses course)
        {
            string courseTitle = course.Title;
            if (!EnrolledCourses.Contains(courseTitle))
            {
                EnrolledCourses.Add(courseTitle);
                Console.WriteLine($"Successfully enrolled in {courseTitle}");
                return true;
            }
            Console.WriteLine($"Already enrolled in {courseTitle}");
            return false;
        }

        public void ViewGrades()
        {
            Console.WriteLine("Grades feature coming soon...");
        }
          
        public override void ShowMenu()
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.Clear();
                Console.WriteLine("===== STUDENT MENU =====");
                Console.WriteLine("1. Enroll Course");
                Console.WriteLine("2. View Enrolled Courses");
                Console.WriteLine("3. View Grades");
                Console.WriteLine("4. Logout");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                       EnrollCourseMenu();
                        break;
                    case "2":
                        //ShowEnrolledCourses();
                        break;
                    case "4":
                        loggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        
        private void EnrollCourseMenu()
        {
          
              Console.Clear();
              CourseService.ShowAllCourses();

              Console.Write("Enter course number to enroll (0 to cancel): ");
              string input = Console.ReadLine();

              if (input == "0") return;

              if (int.TryParse(input, out int courseId))
              {
                  Courses selectedCourse = CourseService.GetCourseById(courseId);

                  if (selectedCourse != null)
                  {
                   
                      EnrollCourse(selectedCourse);
                  }
                  else
                  {
                      Console.WriteLine("Invalid course selection.");
                  }
              }
              else
              {
                  Console.WriteLine("Invalid input.");
              }

              Console.WriteLine("Press any key to continue...");
              Console.ReadKey();
                      
        }

    }
}
