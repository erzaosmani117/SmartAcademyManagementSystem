using System;
using System.Collections.Generic;
using SmartAcademyManagementSystem.DataAccess;

namespace SmartAcademyManagementSystem
{
    static class AssessmentService
    {
        // Memory list is optional for caching
        public static List<Assessments> Assessments = new List<Assessments>();

        // Show all assessments (in-memory list or database)
        public static void ShowAllAssessments()
        {
            Console.WriteLine("===== ASSESSMENTS =====");

            if (Assessments.Count == 0)
            {
                Console.WriteLine("No assessments created yet.");
                return;
            }

            int index = 1;
            foreach (var a in Assessments)
            {
                Console.Write($"{index}. ");
                a.ShowDetails();
                index++;
            }
        }

        // Load assessments from DB for a given course
        public static List<Assessments> GetAssessmentsByCourse(Courses course)
        {
            AssessmentRepository repo = new AssessmentRepository();
            var assessmentsFromDb = repo.GetAssessmentsByCourse(course.CourseId);

            // Optional: update memory for quick access
            Assessments.RemoveAll(a => a.Course.CourseId == course.CourseId);
            Assessments.AddRange(assessmentsFromDb);

            return assessmentsFromDb;
        }

        // Load all assessments (optional)
        public static void LoadAllAssessments()
        {
            AssessmentRepository repo = new AssessmentRepository();
            Assessments = repo.GetAllAssessments();
        }
    }
}
