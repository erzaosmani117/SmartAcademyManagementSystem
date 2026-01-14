using SmartAcademyManagementSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
static class EnrollmentService
{
    public static List<Enrollments> Enrollments = new List<Enrollments>();

    //student parameter represents the student who is enrolling in a course - we passed it in Student class with "this" keyword
    public static void Enroll(Student student)
    {
        Console.Clear();
        Console.WriteLine("┌──────────────────────────────────┐");
        Console.WriteLine("│         ENROLL IN COURSE         │");
        Console.WriteLine("└──────────────────────────────────┘");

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

        bool alreadyEnrolled = Enrollments.Any(e => e.Student == student && e.Course == course);
        if (alreadyEnrolled)
        {
            Console.WriteLine("Already enrolled in this course.");
            Console.ReadKey();
            return;
        }

        string paymentMethod = PaymentService.ChoosePaymentMethod(course.Price);
        if (paymentMethod == null) return;

        Enrollments enrollment = new Enrollments(student, course, paymentMethod);

        // Add to global list
        Enrollments.Add(enrollment);

        // Add to student's personal list
        student.Enrollments.Add(enrollment);

        Console.WriteLine("Enrollment successful!");
        Console.ReadKey();
    }

}
