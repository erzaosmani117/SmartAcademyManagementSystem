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
            try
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
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving courses: {ex.Message}");
                Console.ReadKey(); // ✅ pause even on error
            }
        }

        // Get single course by ID from database
        public static Courses GetCourseById(int id)
        {
            try
            {
                CourseRepository repo = new CourseRepository();
                Courses course = repo.GetCourseById(id);

                if (course == null)
                    Console.WriteLine($"No course found with ID {id}.");

                return course;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving course with ID {id}: {ex.Message}");
                return null;
            }
        }
    }
}
