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

        // Load assessments from DB for a given course
        public static List<Assessments> GetAssessmentsByCourse(Courses course)
        {
            return Assessments.FindAll(a => a.Course == course);
        }
    }
}
