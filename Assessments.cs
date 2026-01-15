using System;

namespace SmartAcademyManagementSystem
{
    class Assessments
    {
        public int AssessmentId { get; private set; }
        public Courses Course { get; private set; }
        public string Title { get; private set; }
        public int MaxScore { get; private set; }

        public Assessments(int id, Courses course, string title, int maxScore)
        {
            AssessmentId = id;
            Course = course;
            Title = title;
            MaxScore = maxScore;
        }

        public void ShowDetails()
        {
            Console.WriteLine($"{Title} (Max Score: {MaxScore})");
        }
    }
}
