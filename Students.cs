using SmartAcademyManagementSystem.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartAcademyManagementSystem
{
    class Student : Users
    {
        public string Address { get; protected set; }
        public DateTime? BirthDate { get; protected set; } // Nullable
        public DateTime EnrollmentDate { get; protected set; }
        public string Status { get; set; } = "active"; // default

        // Stores Enrollment objects (Student-Course relationship + grades)
        public List<Enrollments> Enrollments { get; private set; } = new List<Enrollments>();

        public Student(
            int userId,
            string firstName,
            string lastName,
            string email,
            string password,
            string address,
            DateTime? birthDate,
            DateTime enrollmentDate
        ) : base(userId, firstName, lastName, email, password, "student")
        {
            Address = address;
            BirthDate = birthDate;
            if (enrollmentDate > DateTime.Now)
                throw new ArgumentException("Enrollment date cannot be in the future.");
            EnrollmentDate = enrollmentDate;
        }

        public void EnrollInCourse()
        {
            EnrollmentService.Enroll(this);
        }
        public override void ShowMenu()
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════╗");
                Console.WriteLine("║        🎓 STUDENT DASHBOARD        ║");
                Console.WriteLine("╚════════════════════════════════════╝");
                Console.WriteLine();
                Console.WriteLine("┌──────────────────────────────────┐");
                Console.WriteLine("│    1. 📚 Enroll in Course        │");
                Console.WriteLine("│    2. 👀 View My Courses         │");
                Console.WriteLine("│    3. 📝 Assessments             │");
                Console.WriteLine("│    4. 📊 View Grades             │");
                Console.WriteLine("│    5. 🚪 Logout                  │");
                Console.WriteLine("└──────────────────────────────────┘");
                Console.WriteLine();
                Console.Write("➜ Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        EnrollInCourse();
                        break;
                    case "2":
                        ShowMyCourses();
                        break;
                    case "3":
                        SeeAssessments();
                        break;
                    case "4":
                        SeeMyGrades();
                        break;
                    case "5":
                        loggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void ShowMyCourses()
        {
            Console.Clear();
            Console.WriteLine("┌──────────────────────────────────┐");
            Console.WriteLine("│           MY COURSES             │");
            Console.WriteLine("└──────────────────────────────────┘");

            EnrollmentService.LoadStudentEnrollments(this);

            if (Enrollments.Count == 0)
            {
                Console.WriteLine("You are not enrolled in any courses.");
            }
            else
            {
                int index = 1;
                foreach (var e in Enrollments)
                {
                    Console.WriteLine($"{index}. {e.Course.Title}");
                    e.Course.ShowDetails();
                    index++;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public void SeeMyGrades()
        {
            Console.Clear();
            Console.WriteLine("=== MY GRADES ===");

            EnrollmentService.LoadStudentEnrollments(this);

            if (Enrollments.Count == 0)
            {
                Console.WriteLine("You are not enrolled in any courses.");
                Console.ReadKey();
                return;
            }

            foreach (var enrollment in Enrollments)
            {
                Console.WriteLine($"\nCourse: {enrollment.Course.Title}");
                if (enrollment.Grades.Count == 0)
                {
                    Console.WriteLine("  No grades yet.");
                }
                else
                {
                    foreach (var kvp in enrollment.Grades)
                    {
                        Console.WriteLine($"  Assessment: {kvp.Key.Title} | Score: {kvp.Value} / {kvp.Key.MaxScore}");
                    }
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }


        public void SeeAssessments()
        {
            Console.Clear();
            Console.WriteLine("┌──────────────────────────────────┐");
            Console.WriteLine("│         MY ASSESSMENTS           │");
            Console.WriteLine("└──────────────────────────────────┘");

            if (Enrollments.Count == 0)
            {
                Console.WriteLine("You are not enrolled in any courses.");
                Console.ReadKey();
                return;
            }

            int courseIndex = 1;
            foreach (var e in Enrollments)
            {
                Console.WriteLine($"{courseIndex}. {e.Course.Title}");
                courseIndex++;
            }

            Console.Write("Select a course to view assessments (0 to cancel): ");
            if (!int.TryParse(Console.ReadLine(), out int selectedCourseIndex)
                || selectedCourseIndex < 1
                || selectedCourseIndex > Enrollments.Count)
                return;

            var enrollment = Enrollments[selectedCourseIndex - 1];

            var courseAssessments = AssessmentService.GetAssessmentsByCourse(enrollment.Course);

            if (courseAssessments.Count == 0)
            {
                Console.WriteLine("No assessments for this course yet.");
                Console.ReadKey();
                return;
            }

            int assessIndex = 1;
            foreach (var a in courseAssessments)
            {
                Console.WriteLine($"{assessIndex}. {a.Title} (Max Score: {a.MaxScore})");
                assessIndex++;
            }

            Console.Write("Select an assessment to take (0 to cancel): ");
            if (!int.TryParse(Console.ReadLine(), out int selectedAssessIndex)
                || selectedAssessIndex < 1
                || selectedAssessIndex > courseAssessments.Count)
                return;

            var selectedAssessment = courseAssessments[selectedAssessIndex - 1];

            GradeRepository gradeRepo = new GradeRepository();

            // Insert in DB with score = -1 if not already exists
            var enrollmentObj = enrollment; // already the Enrollment object
            gradeRepo.AddOrUpdateGrade(enrollmentObj.EnrollmentId, selectedAssessment.AssessmentId, -1);

            // Update in-memory dictionary
            if (!enrollment.Grades.ContainsKey(selectedAssessment))
                enrollment.Grades[selectedAssessment] = -1;

            Console.WriteLine($"You are now taking '{selectedAssessment.Title}' for {enrollment.Course.Title}.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
