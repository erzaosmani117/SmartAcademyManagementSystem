using System;
using System.Collections.Generic;
using SmartAcademyManagementSystem.DataAccess;

namespace SmartAcademyManagementSystem
{
    static class AssessmentService
    {
        // Optional memory cache
        public static List<Assessments> Assessments = new List<Assessments>();

        // Show all assessments (from memory or database)
        public static void ShowAllAssessments()
        {
            try
            {
                Console.WriteLine("===== ASSESSMENTS =====");

                // If memory is empty, load from DB
                if (Assessments.Count == 0)
                {
                    AssessmentRepository repo = new AssessmentRepository();
                    Assessments = repo.GetAllAssessments();
                }

                if (Assessments.Count == 0)
                {
                    Console.WriteLine("No assessments created yet.");
                    return;
                }

                int index = 1;
                foreach (var a in Assessments)
                {
                    if (a != null)
                    {
                        Console.Write($"{index}. ");
                        a.ShowDetails();
                        index++;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while displaying assessments: {ex.Message}");
            }
        }


        public static Assessments GetAssessmentById(int id)
        {
            return Assessments.Find(a => a.AssessmentId == id);
        }

        // Get assessments for a specific course (load from DB)
        public static List<Assessments> GetAssessmentsByCourse(Courses course)
        {
            try
            {
                AssessmentRepository repo = new AssessmentRepository();
                List<Assessments> list = repo.GetAssessmentsByCourse(course.CourseId);

                // Optional: update memory cache for this course
                foreach (var a in list)
                {
                    if (!Assessments.Exists(x => x.AssessmentId == a.AssessmentId))
                        Assessments.Add(a);
                }

                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading assessments for course '{course.Title}': {ex.Message}");
                return new List<Assessments>();
            }
        }
    }
}
