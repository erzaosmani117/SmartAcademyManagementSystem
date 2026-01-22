using SmartAcademyManagementSystem;
using SmartAcademyManagementSystem.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;

static class EnrollmentService
{
    // Optional in-memory cache
    public static readonly List<Enrollments> AllEnrollments = new List<Enrollments>();

    /// <summary>
    /// Enroll a student in a course and save to database.
    /// </summary>
    public static void Enroll(Student student)
    {
        try
        {
            Console.Clear();
            Console.WriteLine("┌──────────────────────────────────┐");
            Console.WriteLine("│         ENROLL IN COURSE         │");
            Console.WriteLine("└──────────────────────────────────┘");

            // Show available courses
            CourseService.ShowAllCourses();

            Console.Write("Select course ID: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId))
                return;

            Courses course = CourseService.GetCourseById(courseId);
            if (course == null)
            {
                Console.WriteLine("Course not found.");
                Console.ReadKey();
                return;
            }

            // Check if already enrolled
            bool alreadyEnrolled = student.Enrollments.Any(e => e.Course.CourseId == course.CourseId);
            if (alreadyEnrolled)
            {
                Console.WriteLine("Already enrolled in this course.");
                Console.ReadKey();
                return;
            }

            // Choose payment
            string paymentMethod = PaymentService.ChoosePaymentMethod(course.Price);
            if (paymentMethod == null) return;

            // Add to database first to get enrollment_id
            EnrollmentRepository repo = new EnrollmentRepository();
            int enrollmentId = repo.AddEnrollmentAndGetId(student.UserId, course.CourseId);

            if (enrollmentId == 0)
            {
                Console.WriteLine("Failed to create enrollment in database.");
                Console.ReadKey();
                return;
            }

            // Create enrollment object
            Enrollments enrollment = new Enrollments(student, course, paymentMethod)
            {
                EnrollmentId = enrollmentId
            };

            // Add to memory
            AllEnrollments.Add(enrollment);
            student.Enrollments.Add(enrollment);

            Console.WriteLine("✅ Enrollment successful!");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            Console.ReadKey();
        }
    }

    /// <summary>
    /// Load all enrollments and grades for a student from database.
    /// This should be called immediately after login.
    /// </summary>
    public static void LoadStudentEnrollments(Student student)
    {
        try
        {
            EnrollmentRepository enrollmentRepo = new EnrollmentRepository();
            // Get enrollment IDs for this student (not just course IDs)
            var enrollmentRecords = enrollmentRepo.GetEnrollmentsByStudent(student.UserId);

            // Clear old enrollments
            student.Enrollments.Clear();

            GradeRepository gradeRepo = new GradeRepository();

            var enrollmentsDict = enrollmentRepo.GetEnrollmentsByStudent(student.UserId);

            foreach (var record in enrollmentsDict)
            {
                int enrollmentId = record.Key;
                int courseId = record.Value;

                Courses course = CourseService.GetCourseById(courseId); // pass the integer courseId
                if (course == null) continue;

                var enrollment = new Enrollments(student, course, "LoadedFromDB");

                // Load grades for this enrollment
                var gradesFromDB = gradeRepo.GetGradesByEnrollment(enrollmentId); // NOTE: pass enrollmentId now

                foreach (var g in gradesFromDB)
                {
                    // g is already a Grades object
                    var assessment = g.Assessment; // directly use the object reference

                    if (assessment != null)
                        enrollment.Grades[assessment] = (int)g.Score; // cast decimal to int if needed
                }

                student.Enrollments.Add(enrollment);

                // Ensure enrollment is not duplicated in memory
                if (!AllEnrollments.Exists(e => e.Student == student && e.Course == course))
                    AllEnrollments.Add(enrollment);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading enrollments: {ex.Message}");
        }
    }
}
