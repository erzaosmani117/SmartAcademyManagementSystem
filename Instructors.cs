using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace SmartAcademyManagementSystem
{
    class Instructors : Users
    {
        public string Address { get; private set; }
        public DateTime HireDate { get; private set; }
        public string Specialization { get; private set; }
        public decimal Salary { get; private set; }

        public Instructors(
            int id,
            string firstName,
            string lastName,
            string email,
            string password,
            string address,
            DateTime hireDate,
            string specialization,
            decimal salary)
            : base(id, firstName, lastName, email, password, "Instructor")
        {
           
            Address = address;
            HireDate = hireDate;
            Specialization = specialization;
            Salary = salary;
        }

        public void GradeStudent()
        {
            Console.WriteLine("Grading student...");
        }
        public override void ShowMenu()
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════╗");
                Console.WriteLine("║     🧑‍🏫 INSTRUCTOR MENU         ║");
                Console.WriteLine("╚════════════════════════════════╝");
                Console.WriteLine();
                Console.WriteLine("┌──────────────────────────────┐");
                Console.WriteLine("│  ► 1. 📝 Create Assessment   │");
                Console.WriteLine("│    2. 👥 View Enrollments    │");
                Console.WriteLine("│    3. 📊 Grade Students      │");
                Console.WriteLine("│    4. 🚪 Logout              │");
                Console.WriteLine("└──────────────────────────────┘");
                Console.WriteLine();
                Console.Write("➜ Choose option: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CreateAssessment();
                        break;
                    case "2":
                         ViewEnrollments();  // Already planned
                        break;
                    case "3":
                        GradeStudents(); // We'll implement next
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


        public void CreateAssessment()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════╗");
            Console.WriteLine("║     📝 CREATE ASSESSMENT       ║");
            Console.WriteLine("╚════════════════════════════════╝");

            // Show all courses
            CourseService.ShowAllCourses();

            Console.Write("Enter course ID to assign assessment: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId))
                return;

            Courses course = CourseService.GetCourseById(courseId);
            if (course == null)
            {
                Console.WriteLine("Invalid course ID.");
                Console.ReadKey();
                return;
            }

            Console.Write("Assessment Title: ");
            string title = Console.ReadLine();

            Console.Write("Maximum Score: ");
            if (!int.TryParse(Console.ReadLine(), out int maxScore))
                return;

            Console.Write("Due Date (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dueDate))
                return;

            Assessments assessment = new Assessments(course, title, maxScore, dueDate);
            AssessmentService.Assessments.Add(assessment);

            Console.WriteLine("Assessment created successfully!");
            Console.ReadKey();
        }

        public void GradeStudents()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════╗");
            Console.WriteLine("║        📊GRADE STUDENTS        ║");
            Console.WriteLine("╚════════════════════════════════╝");

            // Show all courses
            CourseService.ShowAllCourses();
            Console.Write("Enter course ID to grade: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId)) return;

            Courses course = CourseService.GetCourseById(courseId);
            if (course == null)
            {
                Console.WriteLine("Invalid course ID.");
                Console.ReadKey();
                return;
            }

            // Show assessments for this course
            var courseAssessments = AssessmentService.GetAssessmentsByCourse(course);
            if (courseAssessments.Count == 0)
            {
                Console.WriteLine("No assessments to grade for this course.");
                Console.ReadKey();
                return;
            }

            int index = 1;
            foreach (var a in courseAssessments)
            {
                Console.WriteLine($"{index}. {a.Title} (Max Score: {a.MaxScore})");
                index++;
            }

            Console.Write("Select assessment to grade (0 to cancel): ");
            if (!int.TryParse(Console.ReadLine(), out int selectedAssessIndex) || selectedAssessIndex < 1 || selectedAssessIndex > courseAssessments.Count)
                return;

            var selectedAssessment = courseAssessments[selectedAssessIndex - 1];

            // Show students who took this assessment
            var enrolledStudents = EnrollmentService.Enrollments
                .FindAll(e => e.Course == course && e.Grades.ContainsKey(selectedAssessment));

            if (enrolledStudents.Count == 0)
            {
                Console.WriteLine("No students have taken this assessment yet.");
                Console.ReadKey();
                return;
            }

            foreach (var e in enrolledStudents)
            {
                Console.WriteLine($"Student: {e.Student.FirstName} {e.Student.LastName}");
                Console.Write($"Enter grade (0-{selectedAssessment.MaxScore}): ");
                if (int.TryParse(Console.ReadLine(), out int grade))
                {
                    e.Grades[selectedAssessment] = grade;
                    Console.WriteLine("Grade assigned successfully.");
                }
                else
                {
                    Console.WriteLine("Invalid grade. Skipping.");
                }
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public void ViewEnrollments()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════╗");
            Console.WriteLine("║       👥 VIEW ENROLLMENTS      ║");
            Console.WriteLine("╚════════════════════════════════╝");


            // Show all courses
            CourseService.ShowAllCourses();

            Console.Write("Enter course ID to view enrollments: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId)) return;

            Courses course = CourseService.GetCourseById(courseId);
            if (course == null)
            {
                Console.WriteLine("Invalid course ID.");
                Console.ReadKey();
                return;
            }

            // Find all enrollments for this course
            var courseEnrollments = EnrollmentService.Enrollments
                .FindAll(e => e.Course == course);

            if (courseEnrollments.Count == 0)
            {
                Console.WriteLine("No students are enrolled in this course yet.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Students enrolled in {course.Title}:");
            foreach (var e in courseEnrollments)
            {
                Console.WriteLine($"- {e.Student.FirstName} {e.Student.LastName}");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

    }
}

