using SmartAcademyManagementSystem;
using System;

class Assessments
{
    public int AssessmentId { get; private set; }
    public Courses Course { get; private set; }
    public string Title { get; private set; }
    public int MaxScore { get; private set; }
    public decimal WeightPercentage { get; set; }   
    public string Type { get; private set; }       
    public DateTime AssessmentDate { get; private set; }

    public Assessments(int id, Courses course, string title, int maxScore, decimal weightPercentage, DateTime assessmentDate, string type)
    {
        AssessmentId = id;
        Course = course;
        Title = title;
        MaxScore = maxScore;
        WeightPercentage = weightPercentage;
        AssessmentDate = assessmentDate;
        Type = type;
    }

    public void ShowDetails()
    {
        Console.WriteLine($"{Title} | Max: {MaxScore} | Weight: {WeightPercentage}% | Type: {Type} | Date: {AssessmentDate:yyyy-MM-dd}");
    }
}
