using System;

namespace SmartAcademyManagementSystem
{
    class Assessments
    {
        public int AssessmentId { get; private set; }
        public Courses Course { get; private set; }
        public string Title { get; private set; }
        public int MaxScore { get; private set; }
        public int weight_percentage { get; set; }

        public DateTime AssessmentDate { get; private set; }
        public Assessments(int id, Courses course, string title, int maxScore, int weight_percentage, DateTime assessmentDate)
        {
            AssessmentId = id;
            Course = course;
            Title = title;
            MaxScore = maxScore;
            this.weight_percentage = weight_percentage;
            AssessmentDate = assessmentDate;
        }

        public void ShowDetails()
        {
            Console.WriteLine($"{Title} | Max: {MaxScore} | Weight: {weight_percentage}% | Date: {AssessmentDate:yyyy-MM-dd}");
        }
    }
}
