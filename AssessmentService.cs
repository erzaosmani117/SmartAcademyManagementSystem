using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem
{
    static class AssessmentService
    {
        public static List<Assessments> Assessments = new List<Assessments>();

        public static void ShowAllAssessments()
        {
            try
            {
                Console.WriteLine("┌──────────────────────────────────┐");
                Console.WriteLine("│           ASSESSMENTS            │");
                Console.WriteLine("└──────────────────────────────────┘");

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

        public static List<Assessments> GetAssessmentsByCourse(Courses course)
        {
            try
            {
                if (course == null)
                    throw new ArgumentNullException(nameof(course), "Course cannot be null.");

                return Assessments.FindAll(a => a.Course == course);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Invalid argument: {ex.Message}");
                return new List<Assessments>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return new List<Assessments>();
            }
        }
    }
}
