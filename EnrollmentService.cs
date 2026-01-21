using SmartAcademyManagementSystem;
using SmartAcademyManagementSystem.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;

static class EnrollmentService
{
    // Optional in-memory cache
    public static readonly List<Enrollments> AllEnrollments = new List<Enrollments>();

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

            // ✅ Check enrollment using student's own enrollments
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

            // Create enrollment object
            Enrollments enrollment = new Enrollments(student, course, paymentMethod);

            // Add to memory
            AllEnrollments.Add(enrollment);
            student.Enrollments.Add(enrollment);

            // Add to database
            try
            {
                EnrollmentRepository repo = new EnrollmentRepository();
                repo.AddEnrollment(student.UserId, course.CourseId);
            }
            catch (Exception dbEx)
            {
                Console.WriteLine($"Error saving enrollment to database: {dbEx.Message}");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("✅ Enrollment successful!");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            Console.ReadKey();
        }
    }

    // Optional: load all enrollments from DB for a student
    public static void LoadStudentEnrollments(Student student)
    {
        try
        {
            EnrollmentRepository repo = new EnrollmentRepository();
            var courseIds = repo.GetCourseIdsByStudent(student.UserId);

            student.Enrollments.Clear();

            foreach (var id in courseIds)
            {
                Courses course = CourseService.GetCourseById(id);
                if (course != null)
                {
                    var enrollment = new Enrollments(student, course, "LoadedFromDB");
                    student.Enrollments.Add(enrollment);

                    if (!AllEnrollments.Exists(e => e.Student == student && e.Course == course))
                        AllEnrollments.Add(enrollment);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading enrollments: {ex.Message}");
        }
    }
}
