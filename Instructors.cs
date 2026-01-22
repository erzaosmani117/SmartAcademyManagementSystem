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
            try
            {
                Console.Clear();
                Console.WriteLine("┌───────────────────────────────┐");
                Console.WriteLine("│         GRADE A STUDENT       │");
                Console.WriteLine("└───────────────────────────────┘");

                // Show all courses
                CourseService.ShowAllCourses();
                Console.Write("Enter course ID to grade (0 to cancel): ");
                if (!int.TryParse(Console.ReadLine(), out int courseId) || courseId == 0)
                    return;

                Courses selectedCourse = CourseService.GetCourseById(courseId);
                if (selectedCourse == null)
                {
                    Console.WriteLine("Invalid course ID.");
                    Console.ReadKey();
                    return;
                }

                // Get students enrolled in this course
                EnrollmentRepository enrollmentRepo = new EnrollmentRepository();
                var enrollments = enrollmentRepo.GetEnrollmentsByCourse(courseId);

                if (enrollments.Count == 0)
                {
                    Console.WriteLine("No students are enrolled in this course yet.");
                    Console.ReadKey();
                    return;
                }

                var studentList = enrollments.Values.ToList();
                for (int i = 0; i < studentList.Count; i++)
                    Console.WriteLine($"{i + 1}. {studentList[i].firstName} {studentList[i].lastName}");

                Console.Write("Select a student to grade (0 to cancel): ");
                if (!int.TryParse(Console.ReadLine(), out int studentIndex) || studentIndex < 1 || studentIndex > studentList.Count)
                    return;

                var selectedStudentInfo = studentList[studentIndex - 1];

                // Show assessments
                var assessments = AssessmentService.GetAssessmentsByCourse(selectedCourse);
                if (assessments.Count == 0)
                {
                    Console.WriteLine("No assessments available for this course yet.");
                    Console.ReadKey();
                    return;
                }

                for (int i = 0; i < assessments.Count; i++)
                    Console.WriteLine($"{i + 1}. {assessments[i].Title} (Max Score: {assessments[i].MaxScore})");

                Console.Write("Select an assessment to grade (0 to cancel): ");
                if (!int.TryParse(Console.ReadLine(), out int assessIndex) || assessIndex < 1 || assessIndex > assessments.Count)
                    return;

                var selectedAssessment = assessments[assessIndex - 1];

                // Enter score as decimal (0 to MaxScore)
                Console.Write($"Enter score (0 to {selectedAssessment.MaxScore}): ");
                if (!int.TryParse(Console.ReadLine(), out int score) || score < 0 || score > selectedAssessment.MaxScore)
                {
                    Console.WriteLine("Invalid score.");
                    Console.ReadKey();
                    return;
                }

                // Find the enrollment object in memory
                var enrollmentObj = EnrollmentService.AllEnrollments
                    .Find(e => e.Student.UserId == selectedStudentInfo.studentId && e.Course.CourseId == courseId);

                if (enrollmentObj != null)
                {
                    GradeRepository gradeRepo = new GradeRepository();
                    // Use enrollment.Id (database matches current schema)
                    gradeRepo.AddOrUpdateGrade(enrollmentObj.Id, selectedAssessment.AssessmentId, score);

                    // Update in-memory dictionary
                    if (!enrollmentObj.Grades.ContainsKey(selectedAssessment))
                        enrollmentObj.Grades[selectedAssessment] = score;
                    else
                        enrollmentObj.Grades[selectedAssessment] = score;
                }

                Console.WriteLine($"✅ {selectedStudentInfo.firstName} {selectedStudentInfo.lastName} graded {score}/{selectedAssessment.MaxScore} for {selectedAssessment.Title}.");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error grading student: {ex.Message}");
                Console.ReadKey();
            }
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
            Console.WriteLine("📝 CREATE ASSESSMENT");

            CourseService.ShowAllCourses();
            Console.Write("Enter course ID: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId)) return;

            Console.Write("Title: ");
            string title = Console.ReadLine();

            Console.Write("Max score: ");
            if (!int.TryParse(Console.ReadLine(), out int maxScore)) return;

            Console.Write("Type (exam / quiz / homework): ");
            string type = Console.ReadLine();

            Console.Write("Weight percentage of this " + type + ": ");
            if (!int.TryParse(Console.ReadLine(), out int weight_percentage)) return;

            Console.Write("Assessment date (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime assessmentDate))
            {
                Console.WriteLine("❌ Invalid date format.");
                Console.ReadKey();
                return;
            }

            AssessmentRepository repo = new AssessmentRepository();
            int newId = repo.AddAssessment(courseId, title, maxScore, type, weight_percentage, assessmentDate);

            Courses course = CourseService.GetCourseById(courseId);

            Assessments assessment = new Assessments(newId, course, title, maxScore, weight_percentage, assessmentDate, type);

            // Add to memory for instructor immediate view
            AssessmentService.Assessments.Add(assessment);

            Console.WriteLine("✅ Assessment created successfully!");
            Console.ReadKey();
        }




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

