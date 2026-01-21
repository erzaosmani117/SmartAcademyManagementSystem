using SmartAcademyManagementSystem.DataAccess;
using SmartAcademyManagementSystem;
using System;
using System.Linq;

static class EnrollmentService
{
    public static void Enroll(Student student)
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

        // ✅ Check enrollment using DB-backed memory (ID comparison)
        bool alreadyEnrolled = student.Enrollments
            .Any(e => e.Course.CourseId == course.CourseId);

        if (alreadyEnrolled)
        {
            Console.WriteLine("Already enrolled in this course.");
            Console.ReadKey();
            return;
        }

        // Choose payment
        string paymentMethod = PaymentService.ChoosePaymentMethod(course.Price);
        if (paymentMethod == null)
            return;

        // Create enrollment object (memory)
        Enrollments enrollment = new Enrollments(student, course, paymentMethod);

        // Add to student memory
        student.Enrollments.Add(enrollment);

        // Persist to database
        EnrollmentRepository repo = new EnrollmentRepository();
        repo.AddEnrollment(student.UserId, course.CourseId);

        Console.WriteLine("Enrollment successful!");
        Console.ReadKey();
    }

    // ✅ Must be called immediately after student login
    public static void LoadStudentEnrollments(Student student)
    {
        EnrollmentRepository repo = new EnrollmentRepository();

        // Fetch course IDs from database
        var courseIds = repo.GetCourseIdsByStudent(student.UserId);

        // Reset in-memory enrollments
        student.Enrollments.Clear();

        foreach (int courseId in courseIds)
        {
            Courses course = CourseService.GetCourseById(courseId);
            if (course != null)
            {
                student.Enrollments.Add(
                    new Enrollments(student, course, "LoadedFromDB")
                );
            }
        }
    }
}
