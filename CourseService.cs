using SmartAcademyManagementSystem.DataAccess;
using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem
{
    static class CourseService
    {
        // Show all courses from database
        public static void ShowAllCourses()
        {
            CourseRepository repo = new CourseRepository();
            var courses = repo.GetAllCourses(); // fetch all courses from DB

            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║          📚 AVAILABLE COURSES            ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.WriteLine();

            if (courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
            }
            else
            {
                foreach (var course in courses)
                    course.ShowDetails();
            }
        }

        // Get single course by ID from database
        public static Courses GetCourseById(int id)
        {
            CourseRepository repo = new CourseRepository();
            return repo.GetCourseById(id); // fetch single course from DB
        }
    }
}
