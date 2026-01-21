using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using SmartAcademyManagementSystem.DataAccess;
using Npgsql;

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
            : base(id, firstName, lastName, email, password, "instructor") // lowercase to match DB
        {
            Address = address;
            if (hireDate > DateTime.Now)
                throw new ArgumentException("Hire date cannot be in the future.");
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
                        //CreateAssessment();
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
        //public int CreateAssessment(int courseId, string title, int maxScore)
        //{
        //    string query = @"INSERT INTO Assessments
        //             (course_id, title, max_score, type)
        //             VALUES (@courseId, @title, @maxScore, @type)
        //             RETURNING id;";

        //    using (var conn = DatabaseConnection.GetConnection())
        //    {
        //        conn.Open();
        //        using (var cmd = new NpgsqlCommand(query, conn))
        //        {
        //            cmd.Parameters.AddWithValue("courseId", courseId);
        //            cmd.Parameters.AddWithValue("title", title);
        //            cmd.Parameters.AddWithValue("maxScore", maxScore);
        //            cmd.Parameters.AddWithValue("type", "regular"); // <-- default type

        //            int newId = Convert.ToInt32(cmd.ExecuteScalar());
        //            return newId;
        //        }
        //    }
        //}


        public void GradeStudents()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════╗");
            Console.WriteLine("║        📊 GRADE STUDENTS       ║");
            Console.WriteLine("╚════════════════════════════════╝");

            // Show all courses
            CourseService.ShowAllCourses();
            Console.Write("Enter course ID to grade: ");
            int courseId;
            if (!int.TryParse(Console.ReadLine(), out courseId)) return;

            Courses course = CourseService.GetCourseById(courseId);
            if (course == null)
            {
                Console.WriteLine("Invalid course ID.");
                Console.ReadKey();
                return;
            }

            // Show assessments for this course
            List<Assessments> courseAssessments = AssessmentService.GetAssessmentsByCourse(course);
            if (courseAssessments.Count == 0)
            {
                Console.WriteLine("No assessments to grade for this course.");
                Console.ReadKey();
                return;
            }

            // List assessments
            int index = 1;
            foreach (var a in courseAssessments)
            {
                Console.WriteLine($"{index}. {a.Title} (Max Score: {a.MaxScore})");
                index++;
            }

            Console.Write("Select assessment to grade (0 to cancel): ");
            int selectedIndex;
            if (!int.TryParse(Console.ReadLine(), out selectedIndex) || selectedIndex < 1 || selectedIndex > courseAssessments.Count)
                return;

            Assessments selectedAssessment = courseAssessments[selectedIndex - 1];

            // Get all enrollments for this course from database
            EnrollmentRepository enrollmentRepo = new EnrollmentRepository();
            Dictionary<int, (int studentId, string firstName, string lastName)> enrollments =
                enrollmentRepo.GetEnrollmentsByCourse(course.CourseId);

            if (enrollments.Count == 0)
            {
                Console.WriteLine("No students are enrolled in this course yet.");
                Console.ReadKey();
                return;
            }

            // Initialize grade repository
            GradeRepository gradeRepo = new GradeRepository();

            // Loop through all enrolled students
            foreach (var enrollment in enrollments)
            {
                int enrollmentId = enrollment.Key;
                string studentName = enrollment.Value.firstName + " " + enrollment.Value.lastName;

                Console.Write($"Enter grade for {studentName} (0-{selectedAssessment.MaxScore}): ");
                int score;
                if (int.TryParse(Console.ReadLine(), out score) && score >= 0 && score <= selectedAssessment.MaxScore)
                {
                    // Add or update grade in database
                    gradeRepo.AddOrUpdateGrade(enrollmentId, selectedAssessment.AssessmentId, score);
                    Console.WriteLine("Grade recorded successfully.");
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

            CourseService.ShowAllCourses();

            Console.Write("Enter course ID to view enrollments: ");
            int courseId;
            if (!int.TryParse(Console.ReadLine(), out courseId)) return;

            Courses course = CourseService.GetCourseById(courseId);
            if (course == null)
            {
                Console.WriteLine("Invalid course ID.");
                Console.ReadKey();
                return;
            }

            EnrollmentRepository repo = new EnrollmentRepository();
            var enrolledStudents = repo.GetEnrollmentsByCourse(courseId);

            if (enrolledStudents.Count == 0)
            {
                Console.WriteLine("No students are enrolled in this course yet.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Students enrolled in {course.Title}:");
            foreach (var enrollment in enrolledStudents)
            {
                string studentName = enrollment.Value.firstName + " " + enrollment.Value.lastName;
                Console.WriteLine($"- {studentName}");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }


    }
}

