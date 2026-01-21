using SmartAcademyManagementSystem.DataAccess;
using SmartAcademyManagementSystem;
using System;
using System.Linq;

static class EnrollmentService
{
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
        int courseId;
        if (!int.TryParse(Console.ReadLine(), out courseId)) return;

            Courses course = CourseService.GetCourseById(courseId);
            if (course == null)
            {
                Console.WriteLine("Course not found.");
                Console.ReadKey();
                return;
            }

        // Check if student is already enrolled
        bool alreadyEnrolled = AllEnrollments.Any(e => e.Student == student && e.Course == course);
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

        // Add to in-memory lists
        AllEnrollments.Add(enrollment);
        student.Enrollments.Add(enrollment);

        // Add to database
        EnrollmentRepository repo = new EnrollmentRepository();
        repo.AddEnrollment(student.UserId, course.CourseId);

            Console.WriteLine("Enrollment successful!");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            Console.ReadKey();
        }
    }


}
