using SmartAcademyManagementSystem;
using SmartAcademyManagementSystem.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;

static class EnrollmentService
{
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

            bool alreadyEnrolled = student.Enrollments.Any(e => e.Course.CourseId == course.CourseId);
            if (alreadyEnrolled)
            {
                Console.WriteLine("Already enrolled in this course.");
                Console.ReadKey();
                return;
            }

            string paymentMethod = PaymentService.ChoosePaymentMethod(course.Price);
            if (paymentMethod == null) return;

            EnrollmentRepository repo = new EnrollmentRepository();
            int enrollmentId = repo.AddEnrollmentAndGetId(student.UserId, course.CourseId);

            if (enrollmentId == 0)
            {
                Console.WriteLine("Failed to create enrollment in database.");
                Console.ReadKey();
                return;
            }

            Enrollments enrollment = new Enrollments(student, course, paymentMethod)
            {
                Id = enrollmentId // <-- assign Id, not EnrollmentId
            };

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
    /// </summary>
    public static void LoadStudentEnrollments(Student student)
    {
        try
        {
            EnrollmentRepository enrollmentRepo = new EnrollmentRepository();
            var enrollmentRecords = enrollmentRepo.GetEnrollmentsByStudent(student.UserId);

            student.Enrollments.Clear();
            GradeRepository gradeRepo = new GradeRepository();

            foreach (var record in enrollmentRecords)
            {
                int enrollmentId = record.Key;
                int courseId = record.Value;

                Courses course = CourseService.GetCourseById(courseId);
                if (course == null) continue;

                var enrollment = new Enrollments(student, course, "LoadedFromDB")
                {
                    Id = enrollmentId // <-- assign Id
                };

                var gradesFromDB = gradeRepo.GetGradesByEnrollment(enrollmentId);

                foreach (var g in gradesFromDB)
                {
                    if (g.Assessment != null && g.Score >= 0)
                        enrollment.Grades[g.Assessment] = (int)g.Score;
                }

                student.Enrollments.Add(enrollment);

                if (!EnrollmentService.AllEnrollments.Exists(e => e.Student == student && e.Course.CourseId == course.CourseId))
                    EnrollmentService.AllEnrollments.Add(enrollment);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading enrollments: {ex.Message}");
        }
    }
}
