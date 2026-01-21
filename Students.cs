using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem
{
    class Student : Users
    {
        public string Address { get; protected set; }
        public DateTime? BirthDate { get; protected set; } // Nullable
        public DateTime EnrollmentDate { get; protected set; }
        public string Status { get; set; } = "active"; // default


        // Stores Enrollment objects (Student-Course relationship + payment)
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
                        EnrollInCourse(); // Handles payment & enrollment
                        break;
                    case "2":
                        ShowMyCourses(); // Shows courses student is enrolled in
                        break;
                    case "3":
                        SeeAssessments(); // Shows assessments per course & mark as taken
                        break;
                    case "4":
                       ShowGrades(); // Show actual grades assigned by instructor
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
            if (Enrollments.Count == 0)
            {
                Console.WriteLine("You are not enrolled in any courses.");
            }
            else
            {
                foreach (var e in Enrollments)
                {
                    e.Course.ShowDetails();
                }
            }
            Console.ReadKey();
        }

        public void SeeAssessments()
        {
            Console.Clear();
            Console.WriteLine("┌──────────────────────────────────┐");
            Console.WriteLine("│         MY ASSESSMENTS           │");
            Console.WriteLine("└──────────────────────────────────┘");

            // Check if the student has enrollments
            if (Enrollments.Count == 0)
            {
                Console.WriteLine("You are not enrolled in any courses.");
                Console.ReadKey();
                return;
            }

            // List all enrolled courses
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

            // Get assessments for this course from DB
            var courseAssessments = AssessmentService.GetAssessmentsByCourse(enrollment.Course);

            if (courseAssessments.Count == 0)
            {
                Console.WriteLine("No assessments for this course yet.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Assessments for {enrollment.Course.Title}:");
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

            // Mark that student attempted the assessment in memory
            if (!enrollment.Grades.ContainsKey(selectedAssessment))
            {
                enrollment.Grades[selectedAssessment] = -1; // -1 means not graded yet
                Console.WriteLine($"You are now taking '{selectedAssessment.Title}' for {enrollment.Course.Title}.");
            }
            else
            {
                Console.WriteLine("You have already taken this assessment.");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }


        public void ShowGrades()
        {
            Console.Clear();
            Console.WriteLine("┌──────────────────────────────────┐");
            Console.WriteLine("│            MY GRADES             │");
            Console.WriteLine("└──────────────────────────────────┘");

            bool anyGrades = false;

            foreach (var enrollment in Enrollments)
            {
                if (enrollment.Grades.Count > 0)
                {
                    anyGrades = true;
                    Console.WriteLine($"Course: {enrollment.Course.Title}");
                    foreach (var g in enrollment.Grades)
                    {
                        string gradeText = g.Value == -1 ? "Not graded yet" : g.Value.ToString();
                        Console.WriteLine($" - {g.Key.Title}: {gradeText} / {g.Key.MaxScore}");
                    }
                }
            }

            if (!anyGrades)
                Console.WriteLine("No grades available yet.");

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

    }

}
