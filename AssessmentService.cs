using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem
{
    static class AssessmentService
    {
        public static List<Assessments> Assessments = new List<Assessments>();

        public static void ShowAllAssessments()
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
                Console.Write($"{index}. ");
                a.ShowDetails();
                index++;
            }
        }

        public static List<Assessments> GetAssessmentsByCourse(Courses course)
        {
            return Assessments.FindAll(a => a.Course == course);
        }
    }
}
