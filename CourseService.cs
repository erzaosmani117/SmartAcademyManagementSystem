using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartAcademyManagementSystem
{
    static class CourseService
    {
        public static List<Courses> Courses = new List<Courses>
        {
            new Courses(1, "C# Programming", 200),
            new Courses(2, "Web Development", 180),
            new Courses(3, "Data Science", 250),
            new Courses(4, "Mobile App Development", 220),
            new Courses(5, "Cloud Computing", 300)
        };

        public static void ShowAllCourses()
        {
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║          📚 AVAILABLE COURSES            ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.WriteLine();    
            //access Courses by their instance - course
            foreach (var course in Courses)
                course.ShowDetails();
        }

        public static Courses GetCourseById(int id)
        {
            return Courses.Find(c => c.CourseId == id);
        }
    }
}
